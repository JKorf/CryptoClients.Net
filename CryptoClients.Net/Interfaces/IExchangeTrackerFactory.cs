using Aster.Net.Interfaces;
using Backpack.Net.Interfaces;
using Binance.Net.Interfaces;
using BingX.Net.Interfaces;
using Bitfinex.Net.Interfaces;
using Bitget.Net.Interfaces;
using Bitstamp.Net.Interfaces;
using Bitvavo.Net.Interfaces;
using Bitunix.Net.Interfaces;
using BloFin.Net.Interfaces;
using Bybit.Net.Interfaces;
using Coinbase.Net.Interfaces;
using CoinW.Net.Interfaces;
using CryptoClients.Net.Models;
using CryptoCom.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Trackers.Klines;
using CryptoExchange.Net.Trackers.Trades;
using CryptoExchange.Net.Trackers.UserData.Interfaces;
using CryptoExchange.Net.Trackers.UserData.Objects;
using DeepCoin.Net.Interfaces;
using GateIo.Net.Interfaces;
using HTX.Net.Interfaces;
using HyperLiquid.Net.Interfaces;
using Kraken.Net.Interfaces;
using Kucoin.Net.Interfaces;
using LBank.Net.Interfaces;
using Lighter.Net.Interfaces;
using Mexc.Net.Interfaces;
using OKX.Net.Interfaces;
using Pionex.Net.Interfaces;
using Polymarket.Net.Interfaces;
using System;
using System.Collections.Generic;
using Tapbit.Net.Interfaces;
using Toobit.Net.Interfaces;
using Upbit.Net.Interfaces;
using Weex.Net.Interfaces;
using WhiteBit.Net.Interfaces;
using XT.Net.Interfaces;

namespace CryptoClients.Net.Interfaces
{
    /// <summary>
    /// Factory for creating tracker instances
    /// </summary>
    public interface IExchangeTrackerFactory
    {
        /// <summary>
        /// Aster tracker factory
        /// </summary>
        IAsterTrackerFactory Aster { get; }
        /// <summary>
        /// Backpack tracker factory
        /// </summary>
        IBackpackTrackerFactory Backpack { get; }
        /// <summary>
        /// Binance tracker factory
        /// </summary>
        IBinanceTrackerFactory Binance { get; }
        /// <summary>
        /// BingX tracker factory
        /// </summary>
        IBingXTrackerFactory BingX { get; }
        /// <summary>
        /// Bitfinex tracker factory
        /// </summary>
        IBitfinexTrackerFactory Bitfinex { get; }
        /// <summary>
        /// Bitget tracker factory
        /// </summary>
        IBitgetTrackerFactory Bitget { get; }
        /// <summary>
        /// Bitstamp tracker factory
        /// </summary>
        IBitstampTrackerFactory Bitstamp { get; }

        /// <summary>
        /// Bitvavo tracker factory
        /// </summary>
        IBitvavoTrackerFactory Bitvavo { get; }
        /// <summary>
        /// Bitunix tracker factory
        /// </summary>
        IBitunixTrackerFactory Bitunix { get; }
        /// <summary>
        /// BloFin tracker factory
        /// </summary>
        IBloFinTrackerFactory BloFin { get; }
        /// <summary>
        /// Bybit tracker factory
        /// </summary>
        IBybitTrackerFactory Bybit { get; }
        /// <summary>
        /// Coinbase tracker factory
        /// </summary>
        ICoinbaseTrackerFactory Coinbase { get; }
        /// <summary>
        /// CoinW tracker factory
        /// </summary>
        ICoinWTrackerFactory CoinW { get; }
        /// <summary>
        /// Crypto.com tracker factory
        /// </summary>
        ICryptoComTrackerFactory CryptoCom { get; }
        /// <summary>
        /// DeepCoin tracker factory
        /// </summary>
        IDeepCoinTrackerFactory DeepCoin { get; }
        /// <summary>
        /// Gate.io tracker factory
        /// </summary>
        IGateIoTrackerFactory GateIo { get; }
        /// <summary>
        /// HTX tracker factory
        /// </summary>
        IHTXTrackerFactory HTX { get; }
        /// <summary>
        /// HyperLiquid tracker factory
        /// </summary>
        IHyperLiquidTrackerFactory HyperLiquid { get; }
        /// <summary>
        /// Kraken tracker factory
        /// </summary>
        IKrakenTrackerFactory Kraken { get; }
        /// <summary>
        /// Kucoin tracker factory
        /// </summary>
        IKucoinTrackerFactory Kucoin { get; }
        /// <summary>
        /// LBank tracker factory
        /// </summary>
        ILBankTrackerFactory LBank { get; }
        /// <summary>
        /// Lighter tracker factory
        /// </summary>
        ILighterTrackerFactory Lighter { get; }
        /// <summary>
        /// Mexc tracker factory
        /// </summary>
        IMexcTrackerFactory Mexc { get; }
        /// <summary>
        /// OKX tracker factory
        /// </summary>
        IOKXTrackerFactory OKX { get; }
        /// <summary>
        /// Pionex tracker factory
        /// </summary>
        IPionexTrackerFactory Pionex { get; }
        /// <summary>
        /// Polymarket tracker factory
        /// </summary>
        IPolymarketTrackerFactory Polymarket { get; }
        /// <summary>
        /// Tapbit tracker factory
        /// </summary>
        ITapbitTrackerFactory Tapbit { get; }
        /// <summary>
        /// Toobit tracker factory
        /// </summary>
        IToobitTrackerFactory Toobit { get; }
        /// <summary>
        /// Upbit tracker factory
        /// </summary>
        IUpbitTrackerFactory Upbit { get; }
        /// <summary>
        /// Weex tracker factory
        /// </summary>
        IWeexTrackerFactory Weex { get; }
        /// <summary>
        /// WhiteBit tracker factory
        /// </summary>
        IWhiteBitTrackerFactory WhiteBit { get; }
        /// <summary>
        /// XT tracker factory
        /// </summary>
        IXTTrackerFactory XT { get; }

        /// <summary>
        /// Check if a kline tracker can be created for the specified exchange, symbol and interval
        /// </summary>
        bool CanCreateKlineTracker(string exchange, SharedSymbol symbol, SharedKlineInterval interval);

        /// <summary>
        /// Create a new kline tracker
        /// </summary>
        /// <param name="exchange">The exchange the tracker is for</param>
        /// <param name="symbol">Symbol the tracker is for</param>
        /// <param name="interval">Interval of the klines</param>
        /// <param name="limit">The max number of klines to be tracked, when the max is reached the oldest klines are removed to make room for newer klines</param>
        /// <param name="period">The max age of the klines to be tracked, any kline older than this period will be removed</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        IKlineTracker? CreateKlineTracker(string exchange, SharedSymbol symbol, SharedKlineInterval interval, int? limit = null, TimeSpan? period = null, ExchangeParameters? exchangeParameters = null);

        /// <summary>
        /// Check if a trade tracker can be created for the specified exchange and symbol
        /// </summary>
        bool CanCreateTradeTracker(string exchange, SharedSymbol symbol);

        /// <summary>
        /// Create a new trade tracker
        /// </summary>
        /// <param name="exchange">The exchange the tracker is for</param>
        /// <param name="symbol">Symbol the tracker is for</param>
        /// <param name="limit">The max number of trades to be tracked, when the max is reached the oldest trades are removed to make room for newer trades</param>
        /// <param name="period">The max age of the trades to be tracked, any trade older than this period will be removed</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        ITradeTracker? CreateTradeTracker(string exchange, SharedSymbol symbol, int? limit = null, TimeSpan? period = null, ExchangeParameters? exchangeParameters = null);

        /// <summary>
        /// Create a new Spot user data tracker for an exchange
        /// </summary>
        /// <param name="exchange">The name of the exchange</param>
        /// <param name="config">Tracker config</param>
        IUserSpotDataTracker? CreateUserSpotDataTracker(string exchange, SpotUserDataTrackerConfig? config = null);

        /// <summary>
        /// Create new Spot user data trackers for all or specified exchanges
        /// </summary>
        /// <param name="config">Tracker config</param>
        /// <param name="exchanges">Filter exchanges to create tracker for</param>
        IUserSpotDataTracker[] CreateUserSpotDataTrackers(SpotUserDataTrackerConfig? config = null, string[]? exchanges = null);

        /// <summary>
        /// Create new Spot user data trackers for all or specified exchanges
        /// </summary>
        /// <param name="userIdentifier">User identifier</param>
        /// <param name="credentials">Credentials</param>
        /// <param name="config">Configuration</param>
        /// <param name="environments">Exchange environments</param>
        /// <param name="exchanges">Filter exchanges to create tracker for</param>
        IUserSpotDataTracker[] CreateUserSpotDataTracker(
            string userIdentifier,
            ExchangeCredentials credentials, 
            SpotUserDataTrackerConfig? config = null,
            Dictionary<string, string>? environments = null,
            string[]? exchanges = null);

        /// <summary>
        /// Create a new Spot user data tracker for an exchange
        /// </summary>
        /// <param name="exchange">The name of the exchange</param>
        /// <param name="userIdentifier">User identifier</param>
        /// <param name="config">Configuration</param>
        /// <param name="credentials">Credentials</param>
        /// <param name="environment">Environment</param>
        IUserSpotDataTracker? CreateUserSpotDataTracker(
            string exchange,
            string userIdentifier,
            ExchangeCredentials credentials,
            SpotUserDataTrackerConfig? config = null,
            string? environment = null);

        /// <summary>
        /// Create a new Futures user data tracker for an exchange
        /// </summary>
        /// <param name="exchange">The name of the exchange</param>
        /// <param name="config">Configuration</param>
        /// <param name="tradeMode">Futures trade mode</param>
        /// <param name="exchangeParameters">Exchange parameters</param>
        IUserFuturesDataTracker? CreateUserFuturesDataTracker(
            string exchange, 
            TradingMode tradeMode,
            FuturesUserDataTrackerConfig? config = null,
            ExchangeParameters? exchangeParameters = null);

        /// <summary>
        /// Create a new Futures user data tracker for all or specified exchanges
        /// </summary>
        /// <param name="config">Configuration</param>
        /// <param name="tradeMode">Futures trade mode</param>
        /// <param name="exchangeParameters">Exchange parameters</param>
        /// <param name="exchanges">Filter exchanges to create tracker for</param>
        IUserFuturesDataTracker[] CreateUserFuturesDataTrackers(
            TradingMode tradeMode,
            FuturesUserDataTrackerConfig? config = null,
            ExchangeParameters? exchangeParameters = null,
            string[]? exchanges = null);

        /// <summary>
        /// Create a new Futures user data tracker for an exchange
        /// </summary>
        /// <param name="exchange">The name of the exchange</param>
        /// <param name="tradeMode">Futures trade mode</param>
        /// <param name="userIdentifier">User identifier</param>
        /// <param name="config">Configuration</param>
        /// <param name="credentials">Credentials</param>
        /// <param name="environment">Environment</param>
        /// <param name="exchangeParameters">Exchange parameters</param>
        IUserFuturesDataTracker? CreateUserFuturesDataTracker(
            string exchange,
            TradingMode tradeMode,
            string userIdentifier,
            ExchangeCredentials credentials,
            FuturesUserDataTrackerConfig? config = null,
            string? environment = null,
            ExchangeParameters? exchangeParameters = null);

        /// <summary>
        /// Create new Futures user data trackers for all or specified exchanges
        /// </summary>
        /// <param name="userIdentifier">User identifier</param>
        /// <param name="tradingMode">Trading mode</param>
        /// <param name="credentials">Credentials</param>
        /// <param name="config">Configuration</param>
        /// <param name="environments">Exchange environments</param>
        /// <param name="exchanges">Filter exchanges to create tracker for</param>
        IUserFuturesDataTracker[] CreateUserFuturesDataTracker(
            string userIdentifier,
            TradingMode tradingMode,
            ExchangeCredentials credentials,
            FuturesUserDataTrackerConfig? config = null,
            Dictionary<string, string>? environments = null,
            string[]? exchanges = null);
    }
}