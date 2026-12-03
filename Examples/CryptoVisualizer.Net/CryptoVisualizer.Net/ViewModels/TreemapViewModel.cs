using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryptoClients.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoVisualizer.Net.ViewModels;

public partial class TreemapViewModel : ViewModelBase
{
    private const int MarketLimit = 40;

    private readonly Dictionary<string, (IGetAllTickers Tickers, IGetSpotSymbols Symbols)> _clients;
    private MarketTile[] _markets = [];
    private CancellationTokenSource? _request;
    private bool _active;

    public string[] Exchanges { get; }

    [ObservableProperty]
    public partial string? SelectedExchange { get; set; }

    [ObservableProperty]
    public partial string[] Quotes { get; set; } = [];

    [ObservableProperty]
    public partial string? SelectedQuote { get; set; }

    [ObservableProperty]
    public partial ISeries[] Series { get; set; } = [];

    [ObservableProperty]
    public partial string? Status { get; set; }

    public TreemapViewModel(IExchangeSharedApiClient client)
    {
        var symbols = client.GetCapabilities(SharedCapabilities.Symbols.GetSpotSymbols, TradingMode.Spot)
            .ToDictionary(result => result.Exchange, result => result.Capability);
        _clients = client.GetCapabilities(SharedCapabilities.Tickers.GetAllTickers, TradingMode.Spot)
            .Where(result => symbols.ContainsKey(result.Exchange))
            .ToDictionary(result => result.Exchange, result => (result.Capability, symbols[result.Exchange]));

        Exchanges = _clients.Keys.Order(StringComparer.OrdinalIgnoreCase).ToArray();
        SelectedExchange = _clients.ContainsKey("Binance") ? "Binance" : Exchanges.FirstOrDefault();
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

    partial void OnSelectedExchangeChanged(string? value) => _ = RefreshAsync();

    partial void OnSelectedQuoteChanged(string? value)
    {
        Series = _markets.Where(market => market.QuoteAsset == value)
            .OrderByDescending(market => market.Volume)
            .Take(MarketLimit)
            .Select(CreateSeries)
            .ToArray();
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task RefreshAsync()
    {
        if (!_active)
            return;

        _request?.Cancel();
        var previousQuote = SelectedQuote;
        _markets = [];
        Series = [];
        SelectedQuote = null;
        Quotes = [];

        if (SelectedExchange is not { } exchange || !_clients.TryGetValue(exchange, out var market))
        {
            Status = Exchanges.Length == 0 ? "No exchanges support spot ticker summaries." : "Choose an exchange.";
            return;
        }

        using var request = new CancellationTokenSource();
        _request = request;
        Status = $"Loading 24h market data from {exchange}…";

        try
        {
            var symbolsTask = market.Symbols.GetSpotSymbolsAsync(new GetSymbolsRequest(TradingMode.Spot), request.Token);
            var tickersTask = market.Tickers.GetAllTickersAsync(new GetTickersRequest(TradingMode.Spot), request.Token);
            await Task.WhenAll(symbolsTask, tickersTask);
            var symbols = await symbolsTask;
            var tickers = await tickersTask;

            if (request.IsCancellationRequested)
                return;

            if (!symbols.Success || !tickers.Success)
            {
                Status = $"Couldn't load market data from {exchange}. {symbols.Error?.Message ?? tickers.Error?.Message}";
                return;
            }

            _markets = GetMarkets(symbols.Data ?? [], tickers.Data ?? []).ToArray();
            Quotes = _markets.Select(tile => tile.QuoteAsset).Distinct().Order(StringComparer.Ordinal).ToArray();
            SelectedQuote = Quotes.FirstOrDefault(quote => quote == previousQuote)
                ?? Quotes.FirstOrDefault(quote => quote == "USDT")
                ?? Quotes.FirstOrDefault(quote => quote == "USD")
                ?? _markets.GroupBy(tile => tile.QuoteAsset).MaxBy(group => group.Count())?.Key;
            Status = Quotes.Length == 0 ? "No spot markets with 24h volume were returned." : null;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            if (!request.IsCancellationRequested)
                Status = $"Couldn't reach {exchange}. Try refreshing.";
        }
        finally
        {
            if (_request == request)
                _request = null;
        }
    }

    private static IEnumerable<MarketTile> GetMarkets(SharedSpotSymbol[] symbols, SharedTicker[] tickers)
    {
        var activeSymbols = symbols.Where(symbol => symbol.Trading && !string.IsNullOrEmpty(symbol.QuoteAsset))
            .DistinctBy(symbol => symbol.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(symbol => symbol.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var ticker in tickers.DistinctBy(ticker => ticker.Symbol, StringComparer.OrdinalIgnoreCase))
        {
            if (!activeSymbols.TryGetValue(ticker.Symbol, out var symbol))
                continue;

            var quoteVolume = ticker.Volumes?.QuantityInQuoteAsset;
            var volume = quoteVolume is { } reportedVolume
                ? (double)reportedVolume
                : (double)(ticker.Volumes?.QuantityInBaseAsset ?? 0) * (double)(ticker.LastPrice ?? 0);

            if (volume > 0)
                yield return new MarketTile(symbol.BaseAsset, symbol.QuoteAsset.ToUpperInvariant(), volume,
                    ticker.ChangePercentage, quoteVolume is null);
        }
    }

    // One series per market lets LiveCharts lay out all weights together while giving each tile its own color.
    private static ISeries CreateSeries(MarketTile market) => new TreemapSeries<MarketTile>
    {
        Name = $"{market.BaseAsset}/{market.QuoteAsset}",
        Values = [market],
        ValueMapper = tile => tile.Volume,
        LabelMapper = tile => $"{tile.BaseAsset}\n{tile.ChangeText}",
        ToolTipLabelFormatter = point => point.Model!.Details,
        DataLabelsSize = 14,
        DataLabelsPaint = new SolidColorPaint(SKColors.White),
        Fill = new SolidColorPaint(market.Change switch
        {
            >= 5 => new SKColor(14, 111, 77),
            > 0 => new SKColor(26, 82, 67),
            <= -5 => new SKColor(157, 44, 66),
            < 0 => new SKColor(105, 41, 58),
            _ => new SKColor(55, 66, 83)
        }),
        Padding = 1,
        CornerRadius = 4
    };

    private sealed record MarketTile(string BaseAsset, string QuoteAsset, double Volume, decimal? Change, bool Estimated)
    {
        public string ChangeText => Change is { } change ? $"{change:+0.00;-0.00;0.00}%" : "—";
        public string Details => $"{BaseAsset}/{QuoteAsset}\n24h change {ChangeText}\n24h volume {(Estimated ? "≈" : "")}{Volume:N2} {QuoteAsset}";
    }
}
