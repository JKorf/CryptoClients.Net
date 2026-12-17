using Aster.Net;
using Backpack.Net;
using Binance.Net;
using BingX.Net;
using Bitfinex.Net;
using Bitget.Net;
using Bitstamp.Net;
using Bitvavo.Net;
using Bitunix.Net;
using BloFin.Net;
using Bybit.Net;
using Coinbase.Net;
using CoinGecko.Net;
using CoinW.Net;
using CryptoCom.Net;
using DeepCoin.Net;
using GateIo.Net;
using HTX.Net;
using HyperLiquid.Net;
using Kraken.Net;
using Kucoin.Net;
using LBank.Net;
using Lighter.Net;
using Mexc.Net;
using OKX.Net;
using Pionex.Net;
using Polymarket.Net;
using Tapbit.Net;
using Toobit.Net;
using Upbit.Net;
using Weex.Net;
using WhiteBit.Net;
using XT.Net;

namespace CryptoClients.Net.Enums
{
    /// <summary>
    /// Platform
    /// </summary>
    public static class Platform
    {
        /// <summary>
        /// Aster
        /// </summary>
        public static string Aster => AsterExchange.ExchangeName;
        /// <summary>
        /// Backpack
        /// </summary>
        public static string Backpack => BackpackExchange.Metadata.Id;
        /// <summary>
        /// Binance
        /// </summary>
        public static string Binance => BinanceExchange.ExchangeName;
        /// <summary>
        /// BingX
        /// </summary>
        public static string BingX => BingXExchange.ExchangeName;
        /// <summary>
        /// Bitfinex
        /// </summary>
        public static string Bitfinex => BitfinexExchange.ExchangeName;
        /// <summary>
        /// Bitget
        /// </summary>
        public static string Bitget => BitgetExchange.ExchangeName;
        /// <summary>
        /// Bitstamp
        /// </summary>
        public static string Bitstamp => BitstampExchange.ExchangeName;
        /// <summary>
        /// Bitvavo
        /// </summary>
        public static string Bitvavo => BitvavoExchange.Metadata.Id;
        /// <summary>
        /// Bitunix
        /// </summary>
        public static string Bitunix => BitunixExchange.Metadata.Id;
        /// <summary>
        /// BloFin
        /// </summary>
        public static string BloFin => BloFinExchange.ExchangeName;
        /// <summary>
        /// Bybit
        /// </summary>
        public static string Bybit => BybitExchange.ExchangeName;
        /// <summary>
        /// Coinbase
        /// </summary>
        public static string Coinbase => CoinbaseExchange.ExchangeName;
        /// <summary>
        /// CoinGecko
        /// </summary>
        public static string CoinGecko => CoinGeckoApi.Metadata.Id;
        /// <summary>
        /// CoinW
        /// </summary>
        public static string CoinW => CoinWExchange.ExchangeName;
        /// <summary>
        /// Crypto.com
        /// </summary>
        public static string CryptoCom => CryptoComExchange.ExchangeName;
        /// <summary>
        /// DeepCoin
        /// </summary>
        public static string DeepCoin => DeepCoinExchange.ExchangeName;
        /// <summary>
        /// Gate.io
        /// </summary>
        public static string GateIo => GateIoExchange.ExchangeName;
        /// <summary>
        /// HTX
        /// </summary>
        public static string HTX => HTXExchange.ExchangeName;
        /// <summary>
        /// HyperLiquid
        /// </summary>
        public static string HyperLiquid => HyperLiquidExchange.ExchangeName;
        /// <summary>
        /// Kraken
        /// </summary>
        public static string Kraken => KrakenExchange.ExchangeName;
        /// <summary>
        /// Kucoin
        /// </summary>
        public static string Kucoin => KucoinExchange.ExchangeName;
        /// <summary>
        /// LBank
        /// </summary>
        public static string LBank => LBankExchange.Metadata.Id;
        /// <summary>
        /// Lighter
        /// </summary>
        public static string Lighter => LighterExchange.ExchangeName;
        /// <summary>
        /// Mexc
        /// </summary>
        public static string Mexc => MexcExchange.ExchangeName;
        /// <summary>
        /// OKX
        /// </summary>
        public static string OKX => OKXExchange.ExchangeName;
        /// <summary>
        /// Pionex
        /// </summary>
        public static string Pionex => PionexExchange.Metadata.Id;
        /// <summary>
        /// Polymarket
        /// </summary>
        public static string Polymarket => PolymarketPlatform.Metadata.Id;
        /// <summary>
        /// Tapbit
        /// </summary>
        public static string Tapbit => TapbitExchange.Metadata.Id;
        /// <summary>
        /// Toobit
        /// </summary>
        public static string Toobit => ToobitExchange.ExchangeName;
        /// <summary>
        /// Upbit
        /// </summary>
        public static string Upbit => UpbitExchange.ExchangeName;
        /// <summary>
        /// Weex
        /// </summary>
        public static string Weex => WeexExchange.Metadata.Id;
        /// <summary>
        /// WhiteBit
        /// </summary>
        public static string WhiteBit => WhiteBitExchange.ExchangeName;
        /// <summary>
        /// XT
        /// </summary>
        public static string XT => XTExchange.ExchangeName;

        /// <summary>
        /// All exchange names
        /// </summary>
        public static string[] All { get; } = new[]
        {
            Aster,
            Backpack,
            Binance,
            BingX,
            Bitfinex,
            Bitget,
            Bitstamp,
            Bitunix,
            Bitvavo,
            BloFin,
            Bybit,
            Coinbase,
            CoinGecko,
            CoinW,
            CryptoCom,
            DeepCoin,
            GateIo,
            HTX,
            HyperLiquid,
            Kraken,
            Kucoin,
            LBank,
            Lighter,
            Mexc,
            OKX,
            Pionex,
            Polymarket,
            Tapbit,
            Toobit,
            Upbit,
            Weex,
            WhiteBit,
            XT
        };
    }
}
