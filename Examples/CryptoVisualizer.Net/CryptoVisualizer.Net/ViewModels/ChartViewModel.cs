using CommunityToolkit.Mvvm.ComponentModel;
using CryptoClients.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace CryptoVisualizer.Net.ViewModels
{
    public partial class ChartViewModel : ViewModelBase
    {
        private const string AllExchanges = "All";
        private const int ChartWindowSeconds = 30;
        private const int HistoryRetentionSeconds = ChartWindowSeconds * 2;
        private const double PricePadding = 0.0005; // 0.05% above and below the price range.

        private readonly IExchangeSharedApiClient _client;
        private readonly Dictionary<string, StepLineSeries<DateTimePoint>> _seriesByExchange = new();
        private readonly AsyncResetEvent _priceRangeRefresh = new(false, true);
        private readonly Task _axisUpdateTask;
        private readonly Task _historyMaintenanceTask;

        private double _lowestPrice = double.MaxValue;
        private double _highestPrice;
        private bool _refreshPriceRangeOnNextTrade;
        private bool _running = true;

        // Shared with the chart so it can read series while socket updates are arriving.
        public object Sync { get; } = new();

        public ObservableCollection<ISeries> Series { get; set; } = [];
        public ObservableCollection<ChartExchangeViewModel> EnabledExchanges { get; set; } = [];
        public string[] Assets { get; set; } = ["BTC", "ETH", "XRP", "SOL"];
        public Func<DateTime, string> Formatter { get; set; } = date => date.ToString("HH:mm:ss");

        [ObservableProperty]
        public string _selectedAsset = "BTC";

        [ObservableProperty]
        public double _minLimit;

        [ObservableProperty]
        public double _maxLimit;

        [ObservableProperty]
        public double _minPrice;

        [ObservableProperty]
        public double _maxPrice;

        public ChartViewModel()
        {
            _client = App.Current.Services.GetRequiredService<IExchangeSharedApiClient>();
            PropertyChanged += OnChartPropertyChanged;

            AddExchangeOption(AllExchanges);
            foreach (var client in _client.GetCapabilities(SharedCapabilities.Trades.SubscribeTrades, TradingMode.Spot))
                AddExchangeOption(client.Exchange);

            _axisUpdateTask = UpdateAxisLimitsAsync();
            _historyMaintenanceTask = MaintainChartHistoryAsync();
        }

        public async Task UnloadAsync()
        {
            _running = false;
            await CloseSubscriptionsAsync();
            await _axisUpdateTask;
            await _historyMaintenanceTask;
        }

        private void AddExchangeOption(string exchangeName)
        {
            var exchange = new ChartExchangeViewModel(exchangeName);
            exchange.PropertyChanged += OnExchangePropertyChanged;
            EnabledExchanges.Add(exchange);
        }

        private void OnChartPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SelectedAsset))
                _ = ChangeAssetAsync();
        }

        private async Task ChangeAssetAsync()
        {
            await CloseSubscriptionsAsync();

            lock (Sync)
            {
                foreach (var (exchangeName, series) in _seriesByExchange)
                {
                    series.Name = exchangeName;
                    ((ObservableCollection<DateTimePoint>)series.Values!).Clear();
                }

                _refreshPriceRangeOnNextTrade = true;
            }

            foreach (var exchange in EnabledExchanges.Where(exchange => exchange.Enabled && exchange.Exchange != AllExchanges))
                await SubscribeExchangeAsync(exchange);
        }

        private async Task CloseSubscriptionsAsync()
        {
            foreach (var exchange in EnabledExchanges)
            {
                if (exchange.Subscription is { } subscription)
                    await subscription.CloseAsync();
            }
        }

        private void OnExchangePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(ChartExchangeViewModel.Enabled) || sender is not ChartExchangeViewModel exchange)
                return;

            if (exchange.Exchange == AllExchanges)
            {
                foreach (var option in EnabledExchanges.Where(option => option.Exchange != AllExchanges))
                    option.Enabled = exchange.Enabled;

                return;
            }

            if (exchange.Enabled)
            {
                AddExchangeSeries(exchange.Exchange);
                _ = SubscribeExchangeAsync(exchange);
                return;
            }

            if (exchange.Subscription is { } subscription)
                _ = subscription.CloseAsync();

            lock (Sync)
            {
                if (_seriesByExchange.Remove(exchange.Exchange, out var series))
                    Series.Remove(series);
            }
        }

        private void AddExchangeSeries(string exchangeName)
        {
            lock (Sync)
            {
                if (_seriesByExchange.ContainsKey(exchangeName))
                    return;

                var series = new StepLineSeries<DateTimePoint>
                {
                    Name = exchangeName,
                    Fill = null,
                    GeometrySize = 5,
                    Values = new ObservableCollection<DateTimePoint>()
                };

                _seriesByExchange.Add(exchangeName, series);
                Series.Add(series);
            }
        }

        private async Task SubscribeExchangeAsync(ChartExchangeViewModel exchange)
        {
            var symbol = new SharedSymbol(TradingMode.Spot, SelectedAsset, SharedSymbol.UsdOrStable);
            var parameters = new ExchangeParameters(new ExchangeParameter("Binance", "Aggregated", true));
            var request = new SubscribeTradeRequest(symbol, parameters);
            var capability = _client.GetCapability<ISubscribeTradesSocket>(exchange.Exchange, TradingMode.Spot)!.Capability;
            var result = await capability.SubscribeToTradeUpdatesAsync(request, OnTradeUpdate);

            if (result.Success)
                exchange.Subscription = result.Data;
        }

        private void OnTradeUpdate(DataEvent<SharedTrade[]> update)
        {
            var trades = update.Data;
            if (trades.Length == 0)
                return;

            lock (Sync)
            {
                if (!_seriesByExchange.TryGetValue(update.Exchange, out var series))
                    return;

                series.Name = $"{update.Exchange}: {FormatPrice(trades[^1].Price)}";

                var points = (ObservableCollection<DateTimePoint>)series.Values!;
                foreach (var trade in trades)
                {
                    var price = (double)trade.Price;
                    points.Add(new DateTimePoint(trade.Timestamp, price));
                    _lowestPrice = Math.Min(_lowestPrice, price);
                    _highestPrice = Math.Max(_highestPrice, price);
                }

                // Recalculate the range as soon as the new asset has prices.
                if (_refreshPriceRangeOnNextTrade)
                {
                    _refreshPriceRangeOnNextTrade = false;
                    _priceRangeRefresh.Set();
                }
            }
        }

        private async Task UpdateAxisLimitsAsync()
        {
            while (_running)
            {
                lock (Sync)
                {
                    var rightEdge = DateTime.UtcNow.AddSeconds(1);
                    MinLimit = rightEdge.AddSeconds(-ChartWindowSeconds).Ticks;
                    MaxLimit = rightEdge.Ticks;
                    MinPrice = _lowestPrice * (1 - PricePadding);
                    MaxPrice = _highestPrice * (1 + PricePadding);
                }

                await Task.Delay(100);
            }
        }

        private async Task MaintainChartHistoryAsync()
        {
            while (_running)
            {
                await _priceRangeRefresh.WaitAsync(TimeSpan.FromSeconds(5));

                lock (Sync)
                {
                    var now = DateTime.UtcNow;
                    var historyCutoff = now.AddSeconds(-HistoryRetentionSeconds);
                    var visibleCutoff = now.AddSeconds(-ChartWindowSeconds);

                    foreach (var series in _seriesByExchange.Values)
                    {
                        var points = (ObservableCollection<DateTimePoint>)series.Values!;
                        var expiredPoints = points.Where(point => point.DateTime <= historyCutoff)
                            .OrderBy(point => point.DateTime)
                            .ToArray();

                        foreach (var point in expiredPoints)
                            points.Remove(point);
                    }

                    var visiblePoints = _seriesByExchange.Values
                        .SelectMany(series => series.Values!)
                        .Where(point => point.DateTime >= visibleCutoff)
                        .ToArray();

                    if (visiblePoints.Length > 0)
                    {
                        _lowestPrice = visiblePoints.Min(point => point.Value!.Value);
                        _highestPrice = visiblePoints.Max(point => point.Value!.Value);
                    }
                }
            }
        }

        private static string FormatPrice(decimal price) => price switch
        {
            > 1000 => price.ToString("F2"),
            > 10 => price.ToString("F3"),
            > 0.1m => price.ToString("F5"),
            _ => price.ToString("F8")
        };
    }
}
