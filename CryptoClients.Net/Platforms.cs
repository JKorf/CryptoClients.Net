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
using CryptoExchange.Net.Objects;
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

namespace CryptoClients.Net
{
    /// <summary>
    /// Information on supported platforms and universal functionality
    /// </summary>
    public static class Platforms
    {
        /// <summary>
        /// Aster platform info
        /// </summary>
        public static PlatformInfo Aster { get; } = AsterExchange.Metadata;

        /// <summary>
        /// Backpack platform info
        /// </summary>
        public static PlatformInfo Backpack { get; } = BackpackExchange.Metadata;

        /// <summary>
        /// Binance platform info
        /// </summary>
        public static PlatformInfo Binance { get; } = BinanceExchange.Metadata;

        /// <summary>
        /// BingX platform info
        /// </summary>
        public static PlatformInfo BingX { get; } = BingXExchange.Metadata;

        /// <summary>
        /// Bitfinex platform info
        /// </summary>
        public static PlatformInfo Bitfinex { get; } = BitfinexExchange.Metadata;

        /// <summary>
        /// Bitget platform info
        /// </summary>
        public static PlatformInfo Bitget { get; } = BitgetExchange.Metadata;

        /// <summary>
        /// Bitstamp platform info
        /// </summary>
        public static PlatformInfo Bitstamp { get; } = BitstampExchange.Metadata;

        /// <summary>
        /// Bitvavo platform info
        /// </summary>
        public static PlatformInfo Bitvavo { get; } = BitvavoExchange.Metadata;

        /// <summary>
        /// Bitunix platform info
        /// </summary>
        public static PlatformInfo Bitunix { get; } = BitunixExchange.Metadata;

        /// <summary>
        /// BloFin platform info
        /// </summary>
        public static PlatformInfo BloFin { get; } = BloFinExchange.Metadata;

        /// <summary>
        /// Bybit platform info
        /// </summary>
        public static PlatformInfo Bybit { get; } = BybitExchange.Metadata;

        /// <summary>
        /// Coinbase platform info
        /// </summary>
        public static PlatformInfo Coinbase { get; } = CoinbaseExchange.Metadata;

        /// <summary>
        /// CoinGecko info
        /// </summary>
        public static PlatformInfo CoinGecko { get; } = CoinGeckoApi.Metadata;

        /// <summary>
        /// CoinW platform info
        /// </summary>
        public static PlatformInfo CoinW { get; } = CoinWExchange.Metadata;

        /// <summary>
        /// Crypto.com platform info
        /// </summary>
        public static PlatformInfo CryptoCom { get; } = CryptoComExchange.Metadata;

        /// <summary>
        /// DeepCoin platform info
        /// </summary>
        public static PlatformInfo DeepCoin { get; } = DeepCoinExchange.Metadata;

        /// <summary>
        /// Gate platform info
        /// </summary>
        public static PlatformInfo GateIo { get; } = GateIoExchange.Metadata;

        /// <summary>
        /// HTX platform info
        /// </summary>
        public static PlatformInfo HTX { get; } = HTXExchange.Metadata;

        /// <summary>
        /// HyperLiquid platform info
        /// </summary>
        public static PlatformInfo HyperLiquid { get; } = HyperLiquidExchange.Metadata;

        /// <summary>
        /// Kraken platform info
        /// </summary>
        public static PlatformInfo Kraken { get; } = KrakenExchange.Metadata;

        /// <summary>
        /// Kucoin platform info
        /// </summary>
        public static PlatformInfo Kucoin { get; } = KucoinExchange.Metadata;

        /// <summary>
        /// LBank platform info
        /// </summary>
        public static PlatformInfo LBank { get; } = LBankExchange.Metadata;

        /// <summary>
        /// Lighter platform info
        /// </summary>
        public static PlatformInfo Lighter { get; } = LighterExchange.Metadata;

        /// <summary>
        /// Mexc platform info
        /// </summary>
        public static PlatformInfo Mexc { get; } = MexcExchange.Metadata;

        /// <summary>
        /// OKX platform info
        /// </summary>
        public static PlatformInfo OKX { get; } = OKXExchange.Metadata;

        /// <summary>
        /// Pionex platform info
        /// </summary>
        public static PlatformInfo Pionex { get; } = PionexExchange.Metadata;

        /// <summary>
        /// Polymarket info
        /// </summary>
        public static PlatformInfo Polymarket { get; } = PolymarketPlatform.Metadata;

        /// <summary>
        /// Tapbit platform info
        /// </summary>
        public static PlatformInfo Tapbit { get; } = TapbitExchange.Metadata;

        /// <summary>
        /// Toobit platform info
        /// </summary>
        public static PlatformInfo Toobit { get; } = ToobitExchange.Metadata;

        /// <summary>
        /// Upbit platform info
        /// </summary>
        public static PlatformInfo Upbit { get; } = UpbitExchange.Metadata;

        /// <summary>
        /// Weex platform info
        /// </summary>
        public static PlatformInfo Weex { get; } = WeexExchange.Metadata;

        /// <summary>
        /// WhiteBit platform info
        /// </summary>
        public static PlatformInfo WhiteBit { get; } = WhiteBitExchange.Metadata;

        /// <summary>
        /// XT platform info
        /// </summary>
        public static PlatformInfo XT { get; } = XTExchange.Metadata;

        /// <summary>
        /// Information on all supported platforms
        /// </summary>
        public static PlatformInfo[] All { get; } = new[]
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
            Kucoin,
            Kraken,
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
