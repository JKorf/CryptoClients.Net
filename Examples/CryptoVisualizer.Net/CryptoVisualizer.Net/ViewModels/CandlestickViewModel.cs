using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryptoClients.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoVisualizer.Net.ViewModels;

public sealed record CandleInterval(string Label, SharedKlineInterval Interval, TimeSpan Duration);

public partial class CandlestickViewModel : ViewModelBase
{
    private const int CandleCount = 120;
    private const int HistoryPrefetchCandles = 8;

    private static readonly CandleInterval[] IntervalOptions =
    [
        new("1 min", SharedKlineInterval.OneMinute, TimeSpan.FromMinutes(1)),
        new("5 min", SharedKlineInterval.FiveMinutes, TimeSpan.FromMinutes(5)),
        new("15 min", SharedKlineInterval.FifteenMinutes, TimeSpan.FromMinutes(15)),
        new("1 hour", SharedKlineInterval.OneHour, TimeSpan.FromHours(1)),
        new("4 hours", SharedKlineInterval.FourHours, TimeSpan.FromHours(4)),
        new("1 day", SharedKlineInterval.OneDay, TimeSpan.FromDays(1))
    ];

    private readonly Dictionary<string, SharedCapabilityResolution<IGetKlines>> _markets;
    private readonly CandlesticksSeries<FinancialPoint, AdaptiveCandlestickGeometry> _candles = new()
    {
        Values = [],
        XToolTipLabelFormatter = point => $"{point.Model!.Date:MMM d, yyyy HH:mm} UTC",
        YToolTipLabelFormatter = point =>
        {
            var candle = point.Model!;
            return $"Open {candle.Open:G8}  High {candle.High:G8}\nLow {candle.Low:G8}  Close {candle.Close:G8}";
        }
    };
    private CancellationTokenSource? _request;
    private DateTime _retryHistoryAfter;
    private bool _active;
    private bool _historyExhausted;
    private bool _updatingIntervals;

    public string[] Exchanges { get; }
    public string[] Assets { get; } = ["BTC", "ETH", "XRP", "SOL"];
    public ISeries[] Series { get; }

    [ObservableProperty]
    public partial string? SelectedExchange { get; set; }

    [ObservableProperty]
    public partial string? SelectedAsset { get; set; }

    [ObservableProperty]
    public partial CandleInterval[] Intervals { get; set; }

    [ObservableProperty]
    public partial CandleInterval? SelectedInterval { get; set; }

    [ObservableProperty]
    public partial Axis[] XAxes { get; set; }

    [ObservableProperty]
    public partial string? Status { get; set; }

    [ObservableProperty]
    public partial string? HistoryStatus { get; set; }

    public CandlestickViewModel(IExchangeSharedApiClient client)
    {
        _markets = client.GetCapabilities(SharedCapabilities.Klines.GetKlines, TradingMode.Spot)
            .ToDictionary(market => market.Exchange);
        Exchanges = _markets.Keys.Order(StringComparer.OrdinalIgnoreCase).ToArray();
        Series = [_candles];
        XAxes = [new Axis()];
        Intervals = [];
        SelectedAsset = Assets[0];
        SelectedExchange = _markets.ContainsKey("Binance") ? "Binance" : Exchanges.FirstOrDefault();
    }

    public void Activate()
    {
        _active = true;
        _ = RefreshAsync();
    }

    public void Deactivate()
    {
        _active = false;
        _request?.Cancel();
    }

    partial void OnSelectedExchangeChanged(string? value)
    {
        var previousInterval = SelectedInterval;
        _updatingIntervals = true;
        Intervals = value is not null && _markets.TryGetValue(value, out var market) && market.Options is GetKlinesOptions options
            ? IntervalOptions.Where(interval => options.IsSupported(interval.Interval)).ToArray()
            : [];

        SelectedInterval = Intervals.FirstOrDefault(option => option == previousInterval)
            ?? Intervals.FirstOrDefault(option => option.Interval == SharedKlineInterval.OneHour)
            ?? Intervals.FirstOrDefault();
        _updatingIntervals = false;
        _ = RefreshAsync();
    }

    partial void OnSelectedAssetChanged(string? value) => _ = RefreshAsync();

    partial void OnSelectedIntervalChanged(CandleInterval? value) => _ = RefreshAsync();

    [RelayCommand]
    private void ResetZoom()
    {
        XAxes[0].MinLimit = null;
        XAxes[0].MaxLimit = null;
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task RefreshAsync()
    {
        if (!_active || _updatingIntervals)
            return;

        _request?.Cancel();
        _candles.Values = [];
        _historyExhausted = false;
        _retryHistoryAfter = default;
        HistoryStatus = null;

        if (SelectedExchange is not { } exchange || !_markets.TryGetValue(exchange, out var market)
            || SelectedAsset is not { } asset || SelectedInterval is not { } interval)
        {
            Status = Exchanges.Length == 0 ? "No exchanges support spot candles." : "Choose an exchange, asset, and interval.";
            return;
        }

        XAxes[0].PropertyChanged -= OnTimeAxisChanged;
        var dateFormat = interval.Duration >= TimeSpan.FromDays(1) ? "MMM d" : "MMM d HH:mm";
        var axis = new Axis
        {
            // Leave room for the candle outline and a gap between intervals.
            UnitWidth = interval.Duration.Ticks * 0.75,
            MinStep = interval.Duration.Ticks,
            // Free panning and zooming can move axis labels beyond the DateTime range.
            Labeler = ticks => ticks >= 0 && ticks < (double)DateTime.MaxValue.Ticks
                ? new DateTime((long)ticks).ToString(dateFormat)
                : string.Empty
        };
        XAxes = [axis];
        axis.PropertyChanged += OnTimeAxisChanged;
        if (await LoadCandlesAsync(market, asset, interval))
            QueueHistoryLoad(axis);
    }

    private void OnTimeAxisChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Axis.MinLimit) && sender is Axis { MinLimit: not null } axis)
            QueueHistoryLoad(axis);
    }

    private void QueueHistoryLoad(Axis axis)
    {
        // Let the chart finish updating its limits before adding candles.
        Dispatcher.UIThread.Post(() => _ = LoadOlderCandlesAsync(axis), DispatcherPriority.Background);
    }

    private async Task LoadOlderCandlesAsync(Axis axis)
    {
        if (!_active || _request is not null || _historyExhausted || DateTime.UtcNow < _retryHistoryAfter
            || axis != XAxes[0] || axis.MinLimit is not double leftEdge
            || _candles.Values is not FinancialPoint[] { Length: > 0 } points
            || SelectedInterval is not { } interval || SelectedAsset is not { } asset
            || SelectedExchange is not { } exchange || !_markets.TryGetValue(exchange, out var market))
            return;

        if (leftEdge <= points[0].Date.Ticks + HistoryPrefetchCandles * interval.Duration.Ticks
            && await LoadCandlesAsync(market, asset, interval, points))
        {
            // The user may have panned beyond this page while it was loading.
            QueueHistoryLoad(axis);
        }
    }

    private async Task<bool> LoadCandlesAsync(SharedCapabilityResolution<IGetKlines> market, string asset,
        CandleInterval interval, FinancialPoint[]? existingPoints = null)
    {
        var exchange = market.Exchange;
        var options = (GetKlinesOptions)market.Options;
        var loadingOlder = existingPoints is not null;
        var oldest = existingPoints?[0].Date;
        // Some exchanges only expose a fixed recent window, which can be fetched in one request.
        var recentWindowOnly = !options.TimePeriodFilterSupport || options.MaxTotalDataPoints <= options.MaxLimit;
        var limit = loadingOlder && recentWindowOnly
            ? options.MaxTotalDataPoints ?? options.MaxLimit
            : Math.Min(CandleCount, options.MaxLimit);
        var exclusiveEnd = recentWindowOnly ? null : oldest;
        var startTime = exclusiveEnd?.Subtract(interval.Duration * limit);
        if (startTime is null && options.TimePeriodFilterSupport && !options.SupportsDescending)
            startTime = DateTime.UtcNow.Subtract(interval.Duration * limit);

        var symbol = new SharedSymbol(TradingMode.Spot, asset, SharedSymbol.UsdOrStable);
        var query = new GetKlinesRequest(symbol, interval.Interval, startTime, exclusiveEnd?.AddMilliseconds(-1), limit,
            direction: options.SupportsDescending ? DataDirection.Descending : null);
        using var request = new CancellationTokenSource();
        _request = request;

        if (loadingOlder)
            HistoryStatus = "Loading older candles…";
        else
            Status = $"Loading {asset} candles from {exchange}…";

        try
        {
            var result = await market.Capability.GetKlinesAsync(query, ct: request.Token);

            if (request.IsCancellationRequested)
                return false;

            if (!result.Success)
            {
                ShowLoadError($"Couldn't load candles from {exchange}. {result.Error?.Message}", loadingOlder);
                return false;
            }

            var points = (result.Data ?? []).Where(candle => oldest is null || candle.OpenTime < oldest)
                .DistinctBy(candle => candle.OpenTime)
                .OrderBy(candle => candle.OpenTime)
                .TakeLast(limit)
                .Select(candle => new FinancialPoint(candle.OpenTime,
                    high: (double)candle.HighPrice, open: (double)candle.OpenPrice,
                    close: (double)candle.ClosePrice, low: (double)candle.LowPrice))
                .ToArray();

            if (existingPoints is null)
            {
                _candles.Name = $"{asset} · {exchange}";
                _candles.Values = points;
                Status = points.Length == 0 ? "No candles were returned for this selection." : null;
                return points.Length > 0;
            }

            if (points.Length > 0)
            {
                FinancialPoint[] combined = [.. points, .. existingPoints];
                _candles.Values = combined;
            }

            _historyExhausted = points.Length == 0 || recentWindowOnly
                || points.Length + existingPoints.Length >= options.MaxTotalDataPoints;
            HistoryStatus = _historyExhausted ? $"No older candles are available from {exchange}." : null;
            return !_historyExhausted;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            if (!request.IsCancellationRequested)
            {
                Trace.TraceWarning("Candlestick request failed: {0}", error);
                ShowLoadError($"Couldn't reach {exchange}.", loadingOlder);
            }
        }
        finally
        {
            if (_request == request)
                _request = null;
        }

        return false;
    }

    private void ShowLoadError(string message, bool loadingOlder)
    {
        if (loadingOlder)
        {
            _retryHistoryAfter = DateTime.UtcNow.AddSeconds(2);
            HistoryStatus = $"{message} Pan away and back to retry.";
        }
        else
        {
            Status = message;
        }
    }
}
