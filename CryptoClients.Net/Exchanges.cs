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
using CryptoClients.Net.Models;
using CryptoCom.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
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
using System;
using System.Linq;
using Tapbit.Net;
using Toobit.Net;
using Upbit.Net;
using Weex.Net;
using WhiteBit.Net;
using XT.Net;

namespace CryptoClients.Net
{
    /// <summary>
    /// Information on supported exchanges and universal functionality
    /// </summary>
    public static class Exchanges
    {
        /// <summary>
        /// Aster exchange info
        /// </summary>
        public static ExchangeInfo Aster { get; } = new ExchangeInfo
        {
            Name = AsterExchange.ExchangeName,
            DisplayName = AsterExchange.DisplayName,
            ImageUrl = AsterExchange.ImageUrl,
            Url = AsterExchange.Url,
            ApiDocsUrl = AsterExchange.ApiDocsUrl,
            Type = AsterExchange.Type,
            ApiEnvironments = AsterEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = AsterExchange.ExchangeName,
                KeyDescription = "The user private key",
                Param1Required = true,
                Param1Description = "The private signing key"
            }
        };

        /// <summary>
        /// Backpack exchange info
        /// </summary>
        public static ExchangeInfo Backpack { get; } = new ExchangeInfo
        {
            Name = BackpackExchange.Metadata.Id,
            DisplayName = BackpackExchange.Metadata.DisplayName,
            ImageUrl = BackpackExchange.Metadata.Logo,
            Url = BackpackExchange.Metadata.Url,
            ApiDocsUrl = BackpackExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = BackpackEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BackpackExchange.Metadata.Id,
                KeyDescription = "Base64-encoded Ed25519 public key",
                Param1Required = true,
                Param1Description = "Base64-encoded 32-byte Ed25519 private seed"
            }
        };

        /// <summary>
        /// Binance exchange info
        /// </summary>
        public static ExchangeInfo Binance { get; } = new ExchangeInfo
        {
            Name = BinanceExchange.ExchangeName,
            DisplayName = BinanceExchange.DisplayName,
            ImageUrl = BinanceExchange.ImageUrl,
            Url = BinanceExchange.Url,
            ApiDocsUrl = BinanceExchange.ApiDocsUrl,
            Type = BinanceExchange.Type,
            ApiEnvironments = BinanceEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BinanceExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// BingX exchange info
        /// </summary>
        public static ExchangeInfo BingX { get; } = new ExchangeInfo
        {
            Name = BingXExchange.ExchangeName,
            DisplayName = BingXExchange.DisplayName,
            ImageUrl = BingXExchange.ImageUrl,
            Url = BingXExchange.Url,
            ApiDocsUrl = BingXExchange.ApiDocsUrl,
            Type = BingXExchange.Type,
            ApiEnvironments = BingXEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BingXExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Bitfinex exchange info
        /// </summary>
        public static ExchangeInfo Bitfinex { get; } = new ExchangeInfo
        {
            Name = BitfinexExchange.ExchangeName,
            DisplayName = BitfinexExchange.DisplayName,
            ImageUrl = BitfinexExchange.ImageUrl,
            Url = BitfinexExchange.Url,
            ApiDocsUrl = BitfinexExchange.ApiDocsUrl,
            Type = BitfinexExchange.Type,
            ApiEnvironments = BitfinexEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BitfinexExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Bitget exchange info
        /// </summary>
        public static ExchangeInfo Bitget { get; } = new ExchangeInfo
        {
            Name = BitgetExchange.ExchangeName,
            DisplayName = BitgetExchange.DisplayName,
            ImageUrl = BitgetExchange.ImageUrl,
            Url = BitgetExchange.Url,
            ApiDocsUrl = BitgetExchange.ApiDocsUrl,
            Type = BitgetExchange.Type,
            ApiEnvironments = BitgetEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BitgetExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret",
                Param2Required = true,
                Param2Description = "Passphrase"
            }
        };

        /// <summary>
        /// Bitstamp exchange info
        /// </summary>
        public static ExchangeInfo Bitstamp { get; } = new ExchangeInfo
        {
            Name = BitstampExchange.ExchangeName,
            DisplayName = BitstampExchange.DisplayName,
            ImageUrl = BitstampExchange.ImageUrl,
            Url = BitstampExchange.Url,
            ApiDocsUrl = BitstampExchange.ApiDocsUrl,
            Type = BitstampExchange.Type,
            ApiEnvironments = BitstampEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BitstampExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Bitunix exchange info
        /// </summary>
        public static ExchangeInfo Bitunix { get; } = new ExchangeInfo
        {
            Name = BitunixExchange.Metadata.Id,
            DisplayName = BitunixExchange.Metadata.DisplayName,
            ImageUrl = BitunixExchange.Metadata.Logo,
            Url = BitunixExchange.Metadata.Url,
            ApiDocsUrl = BitunixExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = BitunixEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BitunixExchange.Metadata.Id,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Bitvavo exchange info
        /// </summary>
        public static ExchangeInfo Bitvavo { get; } = new ExchangeInfo
        {
            Name = BitvavoExchange.Metadata.Id,
            DisplayName = BitvavoExchange.Metadata.DisplayName,
            ImageUrl = BitvavoExchange.Metadata.Logo,
            Url = BitvavoExchange.Metadata.Url,
            ApiDocsUrl = BitvavoExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = BitvavoEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BitvavoExchange.Metadata.Id,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// BloFin exchange info
        /// </summary>
        public static ExchangeInfo BloFin { get; } = new ExchangeInfo
        {
            Name = BloFinExchange.ExchangeName,
            DisplayName = BloFinExchange.DisplayName,
            ImageUrl = BloFinExchange.ImageUrl,
            Url = BloFinExchange.Url,
            ApiDocsUrl = BloFinExchange.ApiDocsUrl,
            Type = BloFinExchange.Type,
            ApiEnvironments = BloFinEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BloFinExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret",
                Param2Required = true,
                Param2Description = "Passphrase"
            }
        };

        /// <summary>
        /// Bybit exchange info
        /// </summary>
        public static ExchangeInfo Bybit { get; } = new ExchangeInfo
        {
            Name = BybitExchange.ExchangeName,
            DisplayName = BybitExchange.DisplayName,
            ImageUrl = BybitExchange.ImageUrl,
            Url = BybitExchange.Url,
            ApiDocsUrl = BybitExchange.ApiDocsUrl,
            Type = BybitExchange.Type,
            ApiEnvironments = BybitEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = BybitExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Coinbase exchange info
        /// </summary>
        public static ExchangeInfo Coinbase { get; } = new ExchangeInfo
        {
            Name = CoinbaseExchange.ExchangeName,
            DisplayName = CoinbaseExchange.DisplayName,
            ImageUrl = CoinbaseExchange.ImageUrl,
            Url = CoinbaseExchange.Url,
            ApiDocsUrl = CoinbaseExchange.ApiDocsUrl,
            Type = CoinbaseExchange.Type,
            ApiEnvironments = CoinbaseEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = CoinbaseExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// CoinW exchange info
        /// </summary>
        public static ExchangeInfo CoinW { get; } = new ExchangeInfo
        {
            Name = CoinWExchange.ExchangeName,
            DisplayName = CoinWExchange.DisplayName,
            ImageUrl = CoinWExchange.ImageUrl,
            Url = CoinWExchange.Url,
            ApiDocsUrl = CoinWExchange.ApiDocsUrl,
            Type = CoinWExchange.Type,
            ApiEnvironments = CoinWEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = CoinWExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Crypto.com exchange info
        /// </summary>
        public static ExchangeInfo CryptoCom { get; } = new ExchangeInfo
        {
            Name = CryptoComExchange.ExchangeName,
            DisplayName = CryptoComExchange.DisplayName,
            ImageUrl = CryptoComExchange.ImageUrl,
            Url = CryptoComExchange.Url,
            ApiDocsUrl = CryptoComExchange.ApiDocsUrl,
            Type = CryptoComExchange.Type,
            ApiEnvironments = CryptoComEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = CryptoComExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// DeepCoin exchange info
        /// </summary>
        public static ExchangeInfo DeepCoin { get; } = new ExchangeInfo
        {
            Name = DeepCoinExchange.ExchangeName,
            DisplayName = DeepCoinExchange.DisplayName,
            ImageUrl = DeepCoinExchange.ImageUrl,
            Url = DeepCoinExchange.Url,
            ApiDocsUrl = DeepCoinExchange.ApiDocsUrl,
            Type = DeepCoinExchange.Type,
            ApiEnvironments = DeepCoinEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = DeepCoinExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret",
                Param2Required = true,
                Param2Description = "Passphrase"
            }
        };

        /// <summary>
        /// GateIo exchange info
        /// </summary>
        public static ExchangeInfo GateIo { get; } = new ExchangeInfo
        {
            Name = GateIoExchange.ExchangeName,
            DisplayName = GateIoExchange.DisplayName,
            ImageUrl = GateIoExchange.ImageUrl,
            Url = GateIoExchange.Url,
            ApiDocsUrl = GateIoExchange.ApiDocsUrl,
            Type = GateIoExchange.Type,
            ApiEnvironments = GateIoEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = GateIoExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// HTX exchange info
        /// </summary>
        public static ExchangeInfo HTX { get; } = new ExchangeInfo
        {
            Name = HTXExchange.ExchangeName,
            DisplayName = HTXExchange.DisplayName,
            ImageUrl = HTXExchange.ImageUrl,
            Url = HTXExchange.Url,
            ApiDocsUrl = HTXExchange.ApiDocsUrl,
            Type = HTXExchange.Type,
            ApiEnvironments = HTXEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = HTXExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// HyperLiquid exchange info
        /// </summary>
        public static ExchangeInfo HyperLiquid { get; } = new ExchangeInfo
        {
            Name = HyperLiquidExchange.ExchangeName,
            DisplayName = HyperLiquidExchange.DisplayName,
            ImageUrl = HyperLiquidExchange.ImageUrl,
            Url = HyperLiquidExchange.Url,
            ApiDocsUrl = HyperLiquidExchange.ApiDocsUrl,
            Type = HyperLiquidExchange.Type,
            ApiEnvironments = HyperLiquidEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = HyperLiquidExchange.ExchangeName,
                KeyDescription = "The public key",
                Param1Required = true,
                Param1Description = "Private key",
                Param2Description = "Set to true when Param1 is the private key of an API wallet signing for the address in Key"
            }
        };

        /// <summary>
        /// Kraken exchange info
        /// </summary>
        public static ExchangeInfo Kraken { get; } = new ExchangeInfo
        {
            Name = KrakenExchange.ExchangeName,
            DisplayName = KrakenExchange.DisplayName,
            ImageUrl = KrakenExchange.ImageUrl,
            Url = KrakenExchange.Url,
            ApiDocsUrl = KrakenExchange.ApiDocsUrl,
            Type = KrakenExchange.Type,
            ApiEnvironments = KrakenEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = KrakenExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Kucoin exchange info
        /// </summary>
        public static ExchangeInfo Kucoin { get; } = new ExchangeInfo
        {
            Name = KucoinExchange.ExchangeName,
            DisplayName = KucoinExchange.DisplayName,
            ImageUrl = KucoinExchange.ImageUrl,
            Url = KucoinExchange.Url,
            ApiDocsUrl = KucoinExchange.ApiDocsUrl,
            Type = KucoinExchange.Type,
            ApiEnvironments = KucoinEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = KucoinExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret",
                Param2Required = true,
                Param2Description = "Passphrase"
            }
        };

        /// <summary>
        /// LBank exchange info
        /// </summary>
        public static ExchangeInfo LBank { get; } = new ExchangeInfo
        {
            Name = LBankExchange.Metadata.Id,
            DisplayName = LBankExchange.Metadata.DisplayName,
            ImageUrl = LBankExchange.Metadata.Logo,
            Url = LBankExchange.Metadata.Url,
            ApiDocsUrl = LBankExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = LBankEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = LBankExchange.Metadata.Id,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Lighter exchange info
        /// </summary>
        public static ExchangeInfo Lighter { get; } = new ExchangeInfo
        {
            Name = LighterExchange.ExchangeName,
            DisplayName = LighterExchange.DisplayName,
            ImageUrl = LighterExchange.ImageUrl,
            Url = LighterExchange.Url,
            ApiDocsUrl = LighterExchange.ApiDocsUrl,
            Type = LighterExchange.Type,
            ApiEnvironments = LighterEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = LighterExchange.ExchangeName,
                KeyDescription = "The public wallet address",
                Param1Required = true,
                Param1Description = "The Lighter account index",
                Param2Required = true,
                Param2Description = "The Lighter API key index",
                Param3Required = true,
                Param3Description = "The Lighter API secret key"
            }
        };

        /// <summary>
        /// Mexc exchange info
        /// </summary>
        public static ExchangeInfo Mexc { get; } = new ExchangeInfo
        {
            Name = MexcExchange.ExchangeName,
            DisplayName = MexcExchange.DisplayName,
            ImageUrl = MexcExchange.ImageUrl,
            Url = MexcExchange.Url,
            ApiDocsUrl = MexcExchange.ApiDocsUrl,
            Type = MexcExchange.Type,
            ApiEnvironments = MexcEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = MexcExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// OKX exchange info
        /// </summary>
        public static ExchangeInfo OKX { get; } = new ExchangeInfo
        {
            Name = OKXExchange.ExchangeName,
            DisplayName = OKXExchange.DisplayName,
            ImageUrl = OKXExchange.ImageUrl,
            Url = OKXExchange.Url,
            ApiDocsUrl = OKXExchange.ApiDocsUrl,
            Type = OKXExchange.Type,
            ApiEnvironments = OKXEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = OKXExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret",
                Param2Required = true,
                Param2Description = "Passphrase"
            }
        };

        /// <summary>
        /// Pionex exchange info
        /// </summary>
        public static ExchangeInfo Pionex { get; } = new ExchangeInfo
        {
            Name = PionexExchange.ExchangeName,
            DisplayName = PionexExchange.Metadata.DisplayName,
            ImageUrl = PionexExchange.Metadata.Logo,
            Url = PionexExchange.Metadata.Url,
            ApiDocsUrl = PionexExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = PionexEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = PionexExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Polymarket exchange info
        /// </summary>
        public static ExchangeInfo Polymarket { get; } = new ExchangeInfo
        {
            Name = PolymarketPlatform.Metadata.Id,
            DisplayName = PolymarketPlatform.Metadata.DisplayName,
            ImageUrl = PolymarketPlatform.Metadata.Logo,
            Url = PolymarketPlatform.Metadata.Url,
            ApiDocsUrl = PolymarketPlatform.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = PolymarketEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = PolymarketPlatform.Metadata.Id,
                KeyDescription = "The proxy secret returned when the proxy was created",
                Param1Required = true,
                Param1Description = "The proxy wallet private key"
            }
        };

        /// <summary>
        /// Tapbit exchange info
        /// </summary>
        public static ExchangeInfo Tapbit { get; } = new ExchangeInfo
        {
            Name = TapbitExchange.Metadata.Id,
            DisplayName = TapbitExchange.Metadata.DisplayName,
            ImageUrl = TapbitExchange.Metadata.Logo,
            Url = TapbitExchange.Metadata.Url,
            ApiDocsUrl = TapbitExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = TapbitEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = TapbitExchange.Metadata.Id,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Toobit exchange info
        /// </summary>
        public static ExchangeInfo Toobit { get; } = new ExchangeInfo
        {
            Name = ToobitExchange.ExchangeName,
            DisplayName = ToobitExchange.DisplayName,
            ImageUrl = ToobitExchange.ImageUrl,
            Url = ToobitExchange.Url,
            ApiDocsUrl = ToobitExchange.ApiDocsUrl,
            Type = ToobitExchange.Type,
            ApiEnvironments = ToobitEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = ToobitExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Upbit exchange info
        /// </summary>
        public static ExchangeInfo Upbit { get; } = new ExchangeInfo
        {
            Name = UpbitExchange.ExchangeName,
            DisplayName = UpbitExchange.DisplayName,
            ImageUrl = UpbitExchange.ImageUrl,
            Url = UpbitExchange.Url,
            ApiDocsUrl = UpbitExchange.ApiDocsUrl,
            Type = UpbitExchange.Type,
            ApiEnvironments = UpbitEnvironment.All,
            DynamicCredentialInfo = (mode) => null
        };

        /// <summary>
        /// Weex exchange info
        /// </summary>
        public static ExchangeInfo Weex { get; } = new ExchangeInfo
        {
            Name = WeexExchange.Metadata.Id,
            DisplayName = WeexExchange.Metadata.DisplayName,
            ImageUrl = WeexExchange.Metadata.Logo,
            Url = WeexExchange.Metadata.Url,
            ApiDocsUrl = WeexExchange.Metadata.ApiDocsUrl,
            Type = ExchangeType.CEX,
            ApiEnvironments = WeexEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = WhiteBitExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret",
                Param2Required = true,
                Param2Description = "Passphrase"
            }
        };

        /// <summary>
        /// WhiteBit exchange info
        /// </summary>
        public static ExchangeInfo WhiteBit { get; } = new ExchangeInfo
        {
            Name = WhiteBitExchange.ExchangeName,
            DisplayName = WhiteBitExchange.DisplayName,
            ImageUrl = WhiteBitExchange.ImageUrl,
            Url = WhiteBitExchange.Url,
            ApiDocsUrl = WhiteBitExchange.ApiDocsUrl,
            Type = WhiteBitExchange.Type,
            ApiEnvironments = WhiteBitEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = WhiteBitExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// XT exchange info
        /// </summary>
        public static ExchangeInfo XT { get; } = new ExchangeInfo
        {
            Name = XTExchange.ExchangeName,
            DisplayName = XTExchange.DisplayName,
            ImageUrl = XTExchange.ImageUrl,
            Url = XTExchange.Url,
            ApiDocsUrl = XTExchange.ApiDocsUrl,
            Type = XTExchange.Type,
            ApiEnvironments = XTEnvironment.All,
            DynamicCredentialInfo = (mode) => new DynamicCredentialInfo
            {
                Exchange = XTExchange.ExchangeName,
                KeyDescription = "The API key",
                Param1Required = true,
                Param1Description = "API secret"
            }
        };

        /// <summary>
        /// Get exchange info by exchange name
        /// </summary>
        public static ExchangeInfo? GetByName(string exchangeName)
            => All.SingleOrDefault(x => x.Name == exchangeName);

        /// <summary>
        /// Information on all supported exchanges
        /// </summary>
        public static ExchangeInfo[] All { get; } = new[]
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
            Tapbit,
            Toobit,
            Upbit,
            Weex,
            WhiteBit,
            XT
        };

        /// <summary>
        /// Event for when a rate limit is triggered in any of the exchange clients
        /// </summary>
        public static event Action<RateLimitEvent> RateLimitTriggered
        {
            add
            {
                AsterExchange.RateLimiter.RateLimitTriggered += value;
                BackpackExchange.RateLimiter.RateLimitTriggered += value;
                BinanceExchange.RateLimiter.RateLimitTriggered += value;
                BingXExchange.RateLimiter.RateLimitTriggered += value;
                BitfinexExchange.RateLimiter.RateLimitTriggered += value;
                BitgetExchange.RateLimiter.RateLimitTriggered += value;
                BitstampExchange.RateLimiter.RateLimitTriggered += value;
                BitvavoExchange.RateLimiter.RateLimitTriggered += value;
                BitunixExchange.RateLimiter.RateLimitTriggered += value;
                BloFinExchange.RateLimiter.RateLimitTriggered += value;
                BybitExchange.RateLimiter.RateLimitTriggered += value;
                CoinbaseExchange.RateLimiter.RateLimitTriggered += value;
                CoinGeckoApi.RateLimiter.RateLimitTriggered += value;
                CoinWExchange.RateLimiter.RateLimitTriggered += value;
                CryptoComExchange.RateLimiter.RateLimitTriggered += value;
                DeepCoinExchange.RateLimiter.RateLimitTriggered += value;
                GateIoExchange.RateLimiter.RateLimitTriggered += value;
                HTXExchange.RateLimiter.RateLimitTriggered += value;
                HyperLiquidExchange.RateLimiter.RateLimitTriggered += value;
                KrakenExchange.RateLimiter.RateLimitTriggered += value;
                KucoinExchange.RateLimiter.RateLimitTriggered += value;
                LBankExchange.RateLimiter.RateLimitTriggered += value;
                LighterExchange.RateLimiter.RateLimitTriggered += value;
                MexcExchange.RateLimiter.RateLimitTriggered += value;
                OKXExchange.RateLimiter.RateLimitTriggered += value;
                PionexExchange.RateLimiter.RateLimitTriggered += value;
                PolymarketPlatform.RateLimiter.RateLimitTriggered += value;
                TapbitExchange.RateLimiter.RateLimitTriggered += value;
                ToobitExchange.RateLimiter.RateLimitTriggered += value;
                UpbitExchange.RateLimiter.RateLimitTriggered += value;
                WeexExchange.RateLimiter.RateLimitTriggered += value;
                WhiteBitExchange.RateLimiter.RateLimitTriggered += value;
                XTExchange.RateLimiter.RateLimitTriggered += value;
            }
            remove
            {
                AsterExchange.RateLimiter.RateLimitTriggered -= value;
                BackpackExchange.RateLimiter.RateLimitTriggered -= value;
                BinanceExchange.RateLimiter.RateLimitTriggered -= value;
                BingXExchange.RateLimiter.RateLimitTriggered -= value;
                BitfinexExchange.RateLimiter.RateLimitTriggered -= value;
                BitgetExchange.RateLimiter.RateLimitTriggered -= value;
                BitstampExchange.RateLimiter.RateLimitTriggered -= value;
                BitvavoExchange.RateLimiter.RateLimitTriggered -= value;
                BitunixExchange.RateLimiter.RateLimitTriggered -= value;
                BloFinExchange.RateLimiter.RateLimitTriggered -= value;
                BybitExchange.RateLimiter.RateLimitTriggered -= value;
                CoinbaseExchange.RateLimiter.RateLimitTriggered -= value;
                CoinGeckoApi.RateLimiter.RateLimitTriggered -= value;
                CoinWExchange.RateLimiter.RateLimitTriggered -= value;
                CryptoComExchange.RateLimiter.RateLimitTriggered -= value;
                DeepCoinExchange.RateLimiter.RateLimitTriggered -= value;
                GateIoExchange.RateLimiter.RateLimitTriggered -= value;
                HTXExchange.RateLimiter.RateLimitTriggered -= value;
                HyperLiquidExchange.RateLimiter.RateLimitTriggered -= value;
                KrakenExchange.RateLimiter.RateLimitTriggered -= value;
                KucoinExchange.RateLimiter.RateLimitTriggered -= value;
                LBankExchange.RateLimiter.RateLimitTriggered -= value;
                LighterExchange.RateLimiter.RateLimitTriggered -= value;
                MexcExchange.RateLimiter.RateLimitTriggered -= value;
                OKXExchange.RateLimiter.RateLimitTriggered -= value;
                PionexExchange.RateLimiter.RateLimitTriggered -= value;
                PolymarketPlatform.RateLimiter.RateLimitTriggered -= value;
                TapbitExchange.RateLimiter.RateLimitTriggered -= value;
                ToobitExchange.RateLimiter.RateLimitTriggered -= value;
                UpbitExchange.RateLimiter.RateLimitTriggered -= value;
                WeexExchange.RateLimiter.RateLimitTriggered -= value;
                WhiteBitExchange.RateLimiter.RateLimitTriggered -= value;
                XTExchange.RateLimiter.RateLimitTriggered -= value;
            }
        }

        /// <summary>
        /// Event when the rate limit is updated. Note that it's only updated when a request is send, so there are no specific updates when the current usage is decaying.
        /// </summary>
        public static event Action<RateLimitUpdateEvent> RateLimitUpdated
        {
            add
            {
                AsterExchange.RateLimiter.RateLimitUpdated += value;
                BackpackExchange.RateLimiter.RateLimitUpdated += value;
                BinanceExchange.RateLimiter.RateLimitUpdated += value;
                BingXExchange.RateLimiter.RateLimitUpdated += value;
                BitfinexExchange.RateLimiter.RateLimitUpdated += value;
                BitgetExchange.RateLimiter.RateLimitUpdated += value;
                BitstampExchange.RateLimiter.RateLimitUpdated += value;
                BitvavoExchange.RateLimiter.RateLimitUpdated += value;
                BitunixExchange.RateLimiter.RateLimitUpdated += value;
                BloFinExchange.RateLimiter.RateLimitUpdated += value;
                BybitExchange.RateLimiter.RateLimitUpdated += value;
                CoinbaseExchange.RateLimiter.RateLimitUpdated += value;
                CoinWExchange.RateLimiter.RateLimitUpdated += value;
                CryptoComExchange.RateLimiter.RateLimitUpdated += value;
                DeepCoinExchange.RateLimiter.RateLimitUpdated += value;
                GateIoExchange.RateLimiter.RateLimitUpdated += value;
                HTXExchange.RateLimiter.RateLimitUpdated += value;
                HyperLiquidExchange.RateLimiter.RateLimitUpdated += value;
                KrakenExchange.RateLimiter.RateLimitUpdated += value;
                KucoinExchange.RateLimiter.RateLimitUpdated += value;
                LBankExchange.RateLimiter.RateLimitUpdated += value;
                LighterExchange.RateLimiter.RateLimitUpdated += value;
                MexcExchange.RateLimiter.RateLimitUpdated += value;
                OKXExchange.RateLimiter.RateLimitUpdated += value;
                PionexExchange.RateLimiter.RateLimitUpdated += value;
                PolymarketPlatform.RateLimiter.RateLimitUpdated += value;
                TapbitExchange.RateLimiter.RateLimitUpdated += value;
                ToobitExchange.RateLimiter.RateLimitUpdated += value;
                UpbitExchange.RateLimiter.RateLimitUpdated += value;
                WeexExchange.RateLimiter.RateLimitUpdated += value;
                WhiteBitExchange.RateLimiter.RateLimitUpdated += value;
                XTExchange.RateLimiter.RateLimitUpdated += value;
            }
            remove
            {
                AsterExchange.RateLimiter.RateLimitUpdated -= value;
                BackpackExchange.RateLimiter.RateLimitUpdated -= value;
                BinanceExchange.RateLimiter.RateLimitUpdated -= value;
                BingXExchange.RateLimiter.RateLimitUpdated -= value;
                BitfinexExchange.RateLimiter.RateLimitUpdated -= value;
                BitgetExchange.RateLimiter.RateLimitUpdated -= value;
                BitstampExchange.RateLimiter.RateLimitUpdated -= value;
                BitvavoExchange.RateLimiter.RateLimitUpdated -= value;
                BitunixExchange.RateLimiter.RateLimitUpdated -= value;
                BloFinExchange.RateLimiter.RateLimitUpdated -= value;
                BybitExchange.RateLimiter.RateLimitUpdated -= value;
                CoinbaseExchange.RateLimiter.RateLimitUpdated -= value;
                CoinWExchange.RateLimiter.RateLimitUpdated -= value;
                CryptoComExchange.RateLimiter.RateLimitUpdated -= value;
                DeepCoinExchange.RateLimiter.RateLimitUpdated -= value;
                GateIoExchange.RateLimiter.RateLimitUpdated -= value;
                HTXExchange.RateLimiter.RateLimitUpdated -= value;
                HyperLiquidExchange.RateLimiter.RateLimitUpdated -= value;
                KrakenExchange.RateLimiter.RateLimitUpdated -= value;
                KucoinExchange.RateLimiter.RateLimitUpdated -= value;
                LBankExchange.RateLimiter.RateLimitUpdated -= value;
                LighterExchange.RateLimiter.RateLimitUpdated -= value;
                MexcExchange.RateLimiter.RateLimitUpdated -= value;
                OKXExchange.RateLimiter.RateLimitUpdated -= value;
                PionexExchange.RateLimiter.RateLimitUpdated -= value;
                PolymarketPlatform.RateLimiter.RateLimitUpdated -= value;
                TapbitExchange.RateLimiter.RateLimitUpdated -= value;
                ToobitExchange.RateLimiter.RateLimitUpdated -= value;
                UpbitExchange.RateLimiter.RateLimitUpdated -= value;
                WeexExchange.RateLimiter.RateLimitUpdated -= value;
                WhiteBitExchange.RateLimiter.RateLimitUpdated -= value;
                XTExchange.RateLimiter.RateLimitUpdated -= value;
            }
        }
    }
}
