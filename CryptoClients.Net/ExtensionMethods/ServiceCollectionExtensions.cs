using Aster.Net;
using Aster.Net.Objects.Options;
using Backpack.Net;
using Backpack.Net.Objects.Options;
using Binance.Net;
using Binance.Net.Objects.Options;
using BingX.Net;
using BingX.Net.Objects.Options;
using Bitfinex.Net;
using Bitfinex.Net.Objects.Options;
using Bitget.Net;
using Bitget.Net.Objects.Options;
using Bitstamp.Net;
using Bitstamp.Net.Objects.Options;
using Bitvavo.Net;
using Bitvavo.Net.Objects.Options;
using Bitunix.Net;
using Bitunix.Net.Objects.Options;
using BloFin.Net;
using BloFin.Net.Objects.Options;
using Bybit.Net;
using Bybit.Net.Objects.Options;
using Coinbase.Net;
using Coinbase.Net.Objects.Options;
using CoinGecko.Net.Objects.Options;
using CoinW.Net;
using CoinW.Net.Objects.Options;
using CryptoClients.Net;
using CryptoClients.Net.Clients;
using CryptoClients.Net.Enums;
using CryptoClients.Net.Interfaces;
using CryptoClients.Net.Models;
using CryptoCom.Net;
using CryptoCom.Net.Objects.Options;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Options;
using DeepCoin.Net;
using DeepCoin.Net.Objects.Options;
using GateIo.Net;
using GateIo.Net.Objects.Options;
using HTX.Net;
using HTX.Net.Objects.Options;
using HyperLiquid.Net;
using HyperLiquid.Net.Objects.Options;
using Kraken.Net;
using Kraken.Net.Objects.Options;
using Kucoin.Net;
using Kucoin.Net.Objects.Options;
using LBank.Net;
using LBank.Net.Objects.Options;
using Lighter.Net;
using Lighter.Net.Objects.Options;
using Mexc.Net;
using Mexc.Net.Objects.Options;
using Microsoft.Extensions.Configuration;
using OKX.Net;
using OKX.Net.Objects.Options;
using Pionex.Net;
using Pionex.Net.Objects.Options;
using Polymarket.Net;
using Polymarket.Net.Objects.Options;
using System;
using System.Collections.Generic;
using Tapbit.Net;
using Tapbit.Net.Objects.Options;
using Toobit.Net;
using Toobit.Net.Objects.Options;
using Upbit.Net;
using Upbit.Net.Objects.Options;
using Weex.Net;
using Weex.Net.Objects.Options;
using WhiteBit.Net;
using WhiteBit.Net.Objects.Options;
using XT.Net;
using XT.Net.Objects.Options;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extensions for DI
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Add all the exchange clients to the service collection as well as the IExchangeRestClient, IExchangeSocketClient and IExchangeOrderBookFactory aggregation interfaces
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="globalOptions">The options to be applied for each exchange services. Can be overridden by providing exchange specific options.</param>
        /// <param name="asterOptions">The options options for the Aster services. Will override options provided in the global options</param>
        /// <param name="backpackOptions">The options for the Backpack services. Will override options provided in the global options</param>
        /// <param name="binanceOptions">The options options for the Binance services. Will override options provided in the global options</param>
        /// <param name="bingxOptions">The options options for the BingX services. Will override options provided in the global options</param>
        /// <param name="bitfinexOptions">The options options for the Bitfinex services. Will override options provided in the global options</param>
        /// <param name="bitgetOptions">The options options for the Bitget services. Will override options provided in the global options</param>
        /// <param name="bitstampOptions">The options options for the Bitstamp services. Will override options provided in the global options</param>
        /// <param name="bitunixOptions">The options options for the Bitunix services. Will override options provided in the global options</param>
        /// <param name="bitvavoOptions">Options for the Bitvavo services. These override the global options.</param>
        /// <param name="bloFinOptions">The options options for the BloFin services. Will override options provided in the global options</param>
        /// <param name="bybitOptions">The options options for the Bybit services. Will override options provided in the global options</param>
        /// <param name="coinbaseOptions">The options options for the Coinbase services. Will override options provided in the global options</param>
        /// <param name="coinGeckoOptions">The options options for the CoinGecko services. Will override options provided in the global options</param>
        /// <param name="coinWOptions">The options options for the CoinW services. Will override options provided in the global options</param>
        /// <param name="cryptoComOptions">The options options for the Crypto.com services. Will override options provided in the global options</param>
        /// <param name="deepCoinOptions">The options options for the DeepCoin services. Will override options provided in the global options</param>
        /// <param name="gateIoOptions">The options options for the Gate.io services. Will override options provided in the global options</param>
        /// <param name="htxOptions">The options options for the HTX services. Will override options provided in the global options</param>
        /// <param name="hyperLiquidOptions">The options options for the HyperLiquid services. Will override options provided in the global options</param>
        /// <param name="krakenOptions">The options options for the Kraken services. Will override options provided in the global options</param>
        /// <param name="kucoinOptions">The options options for the Kucoin services. Will override options provided in the global options</param>
        /// <param name="lBankOptions">The options options for the LBank services. Will override options provided in the global options</param>
        /// <param name="lighterOptions">The options options for the Lighter services. Will override options provided in the global options</param>
        /// <param name="mexcOptions">The options options for the Mexc services. Will override options provided in the global options</param>
        /// <param name="okxOptions">The options options for the OKX services. Will override options provided in the global options</param>
        /// <param name="pionexOptions">The options options for the Pionex services. Will override options provided in the global options</param>
        /// <param name="polymarketOptions">The options options for the Polymarket services. Will override options provided in the global options</param>
        /// <param name="tapbitOptions">The options options for the Tapbit services. Will override options provided in the global options</param>
        /// <param name="toobitOptions">The options options for the Toobit services. Will override options provided in the global options</param>
        /// <param name="upbitOptions">The options options for the Upbit services. Will override options provided in the global options</param>
        /// <param name="weexOptions">The options options for the Weex services. Will override options provided in the global options</param>
        /// <param name="whiteBitOptions">The options options for the WhiteBit services. Will override options provided in the global options</param>
        /// <param name="xtOptions">The options options for the XT services. Will override options provided in the global options</param>
        /// <param name="socketClientLifetime">The lifetime for the Socket clients. Defaults to Singleton</param>
        /// <returns></returns>
        public static IServiceCollection AddCryptoClients(
            this IServiceCollection services,
            Action<GlobalExchangeOptions>? globalOptions = null,
            Action<AsterOptions>? asterOptions = null,
            Action<BackpackOptions>? backpackOptions = null,
            Action<BinanceOptions>? binanceOptions = null,
            Action<BingXOptions>? bingxOptions = null,
            Action<BitfinexOptions>? bitfinexOptions = null,
            Action<BitgetOptions>? bitgetOptions = null,
            Action<BitstampOptions>? bitstampOptions = null,
            Action<BitunixOptions>? bitunixOptions = null,
            Action<BitvavoOptions>? bitvavoOptions = null,
            Action<BloFinOptions>? bloFinOptions = null,
            Action<BybitOptions>? bybitOptions = null,
            Action<CoinbaseOptions>? coinbaseOptions = null,
            Action<CoinGeckoRestOptions>? coinGeckoOptions = null,
            Action<CoinWOptions>? coinWOptions = null,
            Action<CryptoComOptions>? cryptoComOptions = null,
            Action<DeepCoinOptions>? deepCoinOptions = null,
            Action<GateIoOptions>? gateIoOptions = null,
            Action<HTXOptions>? htxOptions = null,
            Action<HyperLiquidOptions>? hyperLiquidOptions = null,
            Action<KrakenOptions>? krakenOptions = null,
            Action<KucoinOptions>? kucoinOptions = null,
            Action<LBankOptions>? lBankOptions = null,
            Action<LighterOptions>? lighterOptions = null,
            Action<MexcOptions>? mexcOptions = null,
            Action<OKXOptions>? okxOptions = null,
            Action<PionexOptions>? pionexOptions = null,
            Action<PolymarketOptions>? polymarketOptions = null,
            Action<TapbitOptions>? tapbitOptions = null,
            Action<ToobitOptions>? toobitOptions = null,
            Action<UpbitOptions>? upbitOptions = null,
            Action<WeexOptions>? weexOptions = null,
            Action<WhiteBitOptions>? whiteBitOptions = null,
            Action<XTOptions>? xtOptions = null,
            ServiceLifetime? socketClientLifetime = null)
        {
            IEnumerable<string>? enabledExchanges = null;

            Action<TOptions> SetGlobalOptionsBase<TOptions, TRestOptions, TSocketOptions, TEnvironment>(GlobalExchangeOptions globalOptions, Action<TOptions>? exchangeDelegate, TEnvironment environment)
                where TOptions : LibraryOptions<TRestOptions, TSocketOptions, TEnvironment>
                where TEnvironment : TradeEnvironment
                where TRestOptions : RestExchangeOptions<TEnvironment>, new()
                where TSocketOptions : SocketExchangeOptions<TEnvironment>, new()
            {
                var optsDelegate = (TOptions options) =>
                {
                    options.Environment = environment;
                    options.SocketClientLifeTime = socketClientLifetime;
                    options.Rest.Proxy = globalOptions.Proxy;
                    options.Socket.Proxy = globalOptions.Proxy;
                    options.Rest.OutputOriginalData = globalOptions.OutputOriginalData ?? options.Rest.OutputOriginalData;
                    options.Socket.OutputOriginalData = globalOptions.OutputOriginalData ?? options.Socket.OutputOriginalData;
                    options.Rest.RequestTimeout = globalOptions.RequestTimeout ?? options.Rest.RequestTimeout;
                    options.Socket.RequestTimeout = globalOptions.RequestTimeout ?? options.Socket.RequestTimeout;
                    options.Rest.RateLimiterEnabled = globalOptions.RateLimiterEnabled ?? options.Rest.RateLimiterEnabled;
                    options.Socket.RateLimiterEnabled = globalOptions.RateLimiterEnabled ?? options.Socket.RateLimiterEnabled;
                    options.Rest.RateLimitingBehaviour = globalOptions.RateLimitingBehaviour ?? options.Rest.RateLimitingBehaviour;
                    options.Socket.RateLimitingBehaviour = globalOptions.RateLimitingBehaviour ?? options.Socket.RateLimitingBehaviour;
                    options.Rest.CachingEnabled = globalOptions.CachingEnabled ?? options.Rest.CachingEnabled;
                    options.Socket.ReconnectPolicy = globalOptions.ReconnectPolicy ?? options.Socket.ReconnectPolicy;
                    options.Socket.ReconnectInterval = globalOptions.ReconnectInterval ?? options.Socket.ReconnectInterval;

                    exchangeDelegate?.Invoke(options);
                };

                return optsDelegate;
            }

            Action<TOptions> SetGlobalOptions<TOptions, TRestOptions, TSocketOptions, TCredentials, TEnvironment>(GlobalExchangeOptions globalOptions, Action<TOptions>? exchangeDelegate, TCredentials? credentials, TEnvironment environment)
                where TOptions : LibraryOptions<TRestOptions, TSocketOptions, TCredentials, TEnvironment> 
                where TCredentials : ApiCredentials
                where TEnvironment : TradeEnvironment
                where TRestOptions : RestExchangeOptions<TEnvironment, TCredentials>, new()
                where TSocketOptions : SocketExchangeOptions<TEnvironment, TCredentials>, new()
            {
                var optsDelegate = (TOptions options) =>
                {
                    SetGlobalOptionsBase<TOptions, TRestOptions, TSocketOptions, TEnvironment>(globalOptions, null, environment)(options);
                    options.ApiCredentials = credentials;

                    exchangeDelegate?.Invoke(options);
                };

                return optsDelegate;
            }

            if (globalOptions != null)
            {
                var global = new GlobalExchangeOptions();
                globalOptions.Invoke(global);
                enabledExchanges = global.EnabledExchanges;

                ExchangeCredentials? credentials = global.ApiCredentials;
                var environments = global.ApiEnvironments;
                asterOptions = SetGlobalOptions<AsterOptions, AsterRestOptions, AsterSocketOptions, AsterCredentials, AsterEnvironment>(global, asterOptions, credentials?.Aster, environments?.TryGetValue(Exchange.Aster, out var asterEnvName) == true ? AsterEnvironment.GetEnvironmentByName(asterEnvName)! : AsterEnvironment.Live);
                backpackOptions = SetGlobalOptions<BackpackOptions, BackpackRestOptions, BackpackSocketOptions, BackpackCredentials, BackpackEnvironment>(global, backpackOptions, credentials?.Backpack, environments?.TryGetValue(Exchange.Backpack, out var backpackEnvName) == true ? BackpackEnvironment.GetEnvironmentByName(backpackEnvName)! : BackpackEnvironment.Live);
                binanceOptions = SetGlobalOptions<BinanceOptions, BinanceRestOptions, BinanceSocketOptions, BinanceCredentials, BinanceEnvironment>(global, binanceOptions, credentials?.Binance, environments?.TryGetValue(Exchange.Binance, out var binanceEnvName) == true ? BinanceEnvironment.GetEnvironmentByName(binanceEnvName)! : BinanceEnvironment.Live);
                bingxOptions = SetGlobalOptions<BingXOptions, BingXRestOptions, BingXSocketOptions, BingXCredentials, BingXEnvironment>(global, bingxOptions, credentials?.BingX, environments?.TryGetValue(Exchange.BingX, out var bingxEnvName) == true ? BingXEnvironment.GetEnvironmentByName(bingxEnvName)! : BingXEnvironment.Live);
                bitfinexOptions = SetGlobalOptions<BitfinexOptions, BitfinexRestOptions, BitfinexSocketOptions, BitfinexCredentials, BitfinexEnvironment>(global, bitfinexOptions, credentials?.Bitfinex, environments?.TryGetValue(Exchange.Bitfinex, out var bitfinexEnvName) == true ? BitfinexEnvironment.GetEnvironmentByName(bitfinexEnvName)! : BitfinexEnvironment.Live);
                bitgetOptions = SetGlobalOptions<BitgetOptions, BitgetRestOptions, BitgetSocketOptions, BitgetCredentials, BitgetEnvironment>(global, bitgetOptions, credentials?.Bitget, environments?.TryGetValue(Exchange.Bitget, out var bitgetEnvName) == true ? BitgetEnvironment.GetEnvironmentByName(bitgetEnvName)! : BitgetEnvironment.Live);
                bitstampOptions = SetGlobalOptions<BitstampOptions, BitstampRestOptions, BitstampSocketOptions, BitstampCredentials, BitstampEnvironment>(global, bitstampOptions, credentials?.Bitstamp, environments?.TryGetValue(Exchange.Bitstamp, out var bitstampEnvName) == true ? BitstampEnvironment.GetEnvironmentByName(bitstampEnvName)! : BitstampEnvironment.Live);
                bitvavoOptions = SetGlobalOptions<BitvavoOptions, BitvavoRestOptions, BitvavoSocketOptions, BitvavoCredentials, BitvavoEnvironment>(global, bitvavoOptions, credentials?.Bitvavo, environments?.TryGetValue(Exchange.Bitvavo, out var bitvavoEnvName) == true ? BitvavoEnvironment.GetEnvironmentByName(bitvavoEnvName)! : BitvavoEnvironment.Live);
                bitunixOptions = SetGlobalOptions<BitunixOptions, BitunixRestOptions, BitunixSocketOptions, BitunixCredentials, BitunixEnvironment>(global, bitunixOptions, credentials?.Bitunix, environments?.TryGetValue(Exchange.Bitunix, out var bitunixEnvName) == true ? BitunixEnvironment.GetEnvironmentByName(bitunixEnvName)! : BitunixEnvironment.Live);
                bloFinOptions = SetGlobalOptions<BloFinOptions, BloFinRestOptions, BloFinSocketOptions, BloFinCredentials, BloFinEnvironment>(global, bloFinOptions, credentials?.BloFin, environments?.TryGetValue(Exchange.BloFin, out var bloFinEnvName) == true ? BloFinEnvironment.GetEnvironmentByName(bloFinEnvName)! : BloFinEnvironment.Live);
                bybitOptions = SetGlobalOptions<BybitOptions, BybitRestOptions, BybitSocketOptions, BybitCredentials, BybitEnvironment>(global, bybitOptions, credentials?.Bybit, environments?.TryGetValue(Exchange.Bybit, out var bybitEnvName) == true ? BybitEnvironment.GetEnvironmentByName(bybitEnvName)! : BybitEnvironment.Live);
                coinbaseOptions = SetGlobalOptions<CoinbaseOptions, CoinbaseRestOptions, CoinbaseSocketOptions, CoinbaseCredentials, CoinbaseEnvironment>(global, coinbaseOptions, credentials?.Coinbase, environments?.TryGetValue(Exchange.Coinbase, out var coinbaseEnvName) == true ? CoinbaseEnvironment.GetEnvironmentByName(coinbaseEnvName)! : CoinbaseEnvironment.Live);
                coinWOptions = SetGlobalOptions<CoinWOptions, CoinWRestOptions, CoinWSocketOptions, CoinWCredentials, CoinWEnvironment>(global, coinWOptions, credentials?.CoinW, environments?.TryGetValue(Exchange.CoinW, out var coinWEnvName) == true ? CoinWEnvironment.GetEnvironmentByName(coinWEnvName)! : CoinWEnvironment.Live);
                cryptoComOptions = SetGlobalOptions<CryptoComOptions, CryptoComRestOptions, CryptoComSocketOptions, CryptoComCredentials, CryptoComEnvironment>(global, cryptoComOptions, credentials?.CryptoCom, environments?.TryGetValue(Exchange.CryptoCom, out var cryptoComEnvName) == true ? CryptoComEnvironment.GetEnvironmentByName(cryptoComEnvName)! : CryptoComEnvironment.Live);
                deepCoinOptions = SetGlobalOptions<DeepCoinOptions, DeepCoinRestOptions, DeepCoinSocketOptions, DeepCoinCredentials, DeepCoinEnvironment>(global, deepCoinOptions, credentials?.DeepCoin, environments?.TryGetValue(Exchange.DeepCoin, out var deepCoinEnvName) == true ? DeepCoinEnvironment.GetEnvironmentByName(deepCoinEnvName)! : DeepCoinEnvironment.Live);
                gateIoOptions = SetGlobalOptions<GateIoOptions, GateIoRestOptions, GateIoSocketOptions, GateIoCredentials, GateIoEnvironment>(global, gateIoOptions, credentials?.GateIo, environments?.TryGetValue(Exchange.GateIo, out var gateEnvName) == true ? GateIoEnvironment.GetEnvironmentByName(gateEnvName)! : GateIoEnvironment.Live);
                htxOptions = SetGlobalOptions<HTXOptions, HTXRestOptions, HTXSocketOptions, HTXCredentials, HTXEnvironment>(global, htxOptions, credentials?.HTX, environments?.TryGetValue(Exchange.HTX, out var htxEnvName) == true ? HTXEnvironment.GetEnvironmentByName(htxEnvName)! : HTXEnvironment.Live);
                hyperLiquidOptions = SetGlobalOptions<HyperLiquidOptions, HyperLiquidRestOptions, HyperLiquidSocketOptions, HyperLiquidCredentials, HyperLiquidEnvironment>(global, hyperLiquidOptions, credentials?.HyperLiquid, environments?.TryGetValue(Exchange.HyperLiquid, out var hyperLiquidEnvName) == true ? HyperLiquidEnvironment.GetEnvironmentByName(hyperLiquidEnvName)! : HyperLiquidEnvironment.Live);
                krakenOptions = SetGlobalOptions<KrakenOptions, KrakenRestOptions, KrakenSocketOptions, KrakenCredentials, KrakenEnvironment>(global, krakenOptions, credentials?.Kraken, environments?.TryGetValue(Exchange.Kraken, out var krakenEnvName) == true ? KrakenEnvironment.GetEnvironmentByName(krakenEnvName)! : KrakenEnvironment.Live);
                kucoinOptions = SetGlobalOptions<KucoinOptions, KucoinRestOptions, KucoinSocketOptions, KucoinCredentials, KucoinEnvironment>(global, kucoinOptions, credentials?.Kucoin, environments?.TryGetValue(Exchange.Kucoin, out var kucoinEnvName) == true ? KucoinEnvironment.GetEnvironmentByName(kucoinEnvName)! : KucoinEnvironment.Live);
                lBankOptions = SetGlobalOptions<LBankOptions, LBankRestOptions, LBankSocketOptions, LBankCredentials, LBankEnvironment>(global, lBankOptions, credentials?.LBank, environments?.TryGetValue(Exchange.LBank, out var lBankEnvName) == true ? LBankEnvironment.GetEnvironmentByName(lBankEnvName)! : LBankEnvironment.Live);
                lighterOptions = SetGlobalOptions<LighterOptions, LighterRestOptions, LighterSocketOptions, LighterCredentials, LighterEnvironment>(global, lighterOptions, credentials?.Lighter, environments?.TryGetValue(Exchange.Lighter, out var lighterEnvName) == true ? LighterEnvironment.GetEnvironmentByName(lighterEnvName)! : LighterEnvironment.Live);
                mexcOptions = SetGlobalOptions<MexcOptions, MexcRestOptions, MexcSocketOptions, MexcCredentials, MexcEnvironment>(global, mexcOptions, credentials?.Mexc, environments?.TryGetValue(Exchange.Mexc, out var mexcEnvName) == true ? MexcEnvironment.GetEnvironmentByName(mexcEnvName)! : MexcEnvironment.Live);
                okxOptions = SetGlobalOptions<OKXOptions, OKXRestOptions, OKXSocketOptions, OKXCredentials, OKXEnvironment>(global, okxOptions, credentials?.OKX, environments?.TryGetValue(Exchange.OKX, out var okxEnvName) == true ? OKXEnvironment.GetEnvironmentByName(okxEnvName)! : OKXEnvironment.Live);
                pionexOptions = SetGlobalOptions<PionexOptions, PionexRestOptions, PionexSocketOptions, PionexCredentials, PionexEnvironment>(global, pionexOptions, credentials?.Pionex, environments?.TryGetValue(Exchange.Pionex, out var pionexEnvName) == true ? PionexEnvironment.GetEnvironmentByName(pionexEnvName)! : PionexEnvironment.Live);
                polymarketOptions = SetGlobalOptions<PolymarketOptions, PolymarketRestOptions, PolymarketSocketOptions, PolymarketCredentials, PolymarketEnvironment>(global, polymarketOptions, credentials?.Polymarket, environments?.TryGetValue(Platform.Polymarket, out var polymarketEnvName) == true ? PolymarketEnvironment.GetEnvironmentByName(polymarketEnvName)! : PolymarketEnvironment.Live);
                tapbitOptions = SetGlobalOptions<TapbitOptions, TapbitRestOptions, TapbitSocketOptions, TapbitCredentials, TapbitEnvironment>(global, tapbitOptions, credentials?.Tapbit, environments?.TryGetValue(Exchange.Tapbit, out var tapbitEnvName) == true ? TapbitEnvironment.GetEnvironmentByName(tapbitEnvName)! : TapbitEnvironment.Live);
                toobitOptions = SetGlobalOptions<ToobitOptions, ToobitRestOptions, ToobitSocketOptions, ToobitCredentials, ToobitEnvironment>(global, toobitOptions, credentials?.Toobit, environments?.TryGetValue(Exchange.Toobit, out var tooBitEnvName) == true ? ToobitEnvironment.GetEnvironmentByName(tooBitEnvName)! : ToobitEnvironment.Live);
                upbitOptions = SetGlobalOptionsBase<UpbitOptions, UpbitRestOptions, UpbitSocketOptions, UpbitEnvironment>(global, upbitOptions, environments?.TryGetValue(Exchange.Upbit, out var upbitEnvName) == true ? UpbitEnvironment.GetEnvironmentByName(upbitEnvName)! : UpbitEnvironment.Live);
                weexOptions = SetGlobalOptions<WeexOptions, WeexRestOptions, WeexSocketOptions, WeexCredentials, WeexEnvironment>(global, weexOptions, credentials?.Weex, environments?.TryGetValue(Exchange.Weex, out var weexEnvName) == true ? WeexEnvironment.GetEnvironmentByName(weexEnvName)! : WeexEnvironment.Live);
                whiteBitOptions = SetGlobalOptions<WhiteBitOptions, WhiteBitRestOptions, WhiteBitSocketOptions, WhiteBitCredentials, WhiteBitEnvironment>(global, whiteBitOptions, credentials?.WhiteBit, environments?.TryGetValue(Exchange.WhiteBit, out var whiteBitEnvName) == true ? WhiteBitEnvironment.GetEnvironmentByName(whiteBitEnvName)! : WhiteBitEnvironment.Live);
                xtOptions = SetGlobalOptions<XTOptions, XTRestOptions, XTSocketOptions, XTCredentials, XTEnvironment>(global, xtOptions, credentials?.XT, environments?.TryGetValue(Exchange.XT, out var xtEnvName) == true ? XTEnvironment.GetEnvironmentByName(xtEnvName)! : XTEnvironment.Live);
            }

            services.AddAster(asterOptions);
            services.AddBackpack(backpackOptions);
            services.AddBinance(binanceOptions);
            services.AddBingX(bingxOptions);
            services.AddBitfinex(bitfinexOptions);
            services.AddBitget(bitgetOptions);
            services.AddBitstamp(bitstampOptions);
            services.AddBitvavo(bitvavoOptions);
            services.AddBitunix(bitunixOptions);
            services.AddBloFin(bloFinOptions);
            services.AddBybit(bybitOptions);
            services.AddCoinbase(coinbaseOptions);
            services.AddCoinW(coinWOptions);
            services.AddCoinGecko(coinGeckoOptions);
            services.AddCryptoCom(cryptoComOptions);
            services.AddDeepCoin(deepCoinOptions);
            services.AddGateIo(gateIoOptions);
            services.AddHTX(htxOptions);
            services.AddHyperLiquid(hyperLiquidOptions);
            services.AddKraken(krakenOptions);
            services.AddKucoin(kucoinOptions);
            services.AddLBank(lBankOptions);
            services.AddLighter(lighterOptions);
            services.AddMexc(mexcOptions);
            services.AddOKX(okxOptions);
            services.AddPionex(pionexOptions);
            services.AddPolymarket(polymarketOptions);
            services.AddTapbit(tapbitOptions);
            services.AddToobit(toobitOptions);
            services.AddUpbit(upbitOptions);
            services.AddWeex(weexOptions);
            services.AddWhiteBit(whiteBitOptions);
            services.AddXT(xtOptions);

            services.AddTransient<IExchangeRestClient>(_ => new ExchangeRestClient(enabledExchanges, _));

            services.AddTransient<IExchangeSharedApiClient>(
                serviceProvider => new ExchangeSharedApiClient(
                    serviceProvider.GetRequiredService<IExchangeRestClient>(),
                    serviceProvider.GetRequiredService<IExchangeSocketClient>(),
                    enabledExchanges,
                    serviceProvider));

            services.Add(new ServiceDescriptor(typeof(IExchangeSocketClient),
                x => new ExchangeSocketClient(enabledExchanges, x),
                socketClientLifetime ?? ServiceLifetime.Singleton));

            services.AddTransient<IExchangeClientOrderBookFactory>(x => new ExchangeClientOrderBookFactory(enabledExchanges, x));
            services.AddTransient<IExchangeOrderBookFactory>(x => new ExchangeOrderBookFactory(enabledExchanges, x));
            services.AddTransient<IExchangeTrackerFactory>(x => new ExchangeTrackerFactory(enabledExchanges, x));
            services.AddTransient<IExchangeUserClientProvider>(x => new ExchangeUserClientProvider(enabledExchanges, x));
            return services;
        }

        /// <summary>
        /// Add all the exchange clients to the service collection as well as the IExchangeRestClient, IExchangeSocketClient and IExchangeOrderBookFactory aggregation interfaces
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration (section) to load configuration from</param>
        /// <param name="socketClientLifetime">The lifetime for the Socket clients. Defaults to Singleton</param>
        /// <returns></returns>
        public static IServiceCollection AddCryptoClients(
            this IServiceCollection services,
            IConfiguration configuration,
            ServiceLifetime? socketClientLifetime = null)
        {
            var globalOptions = new GlobalExchangeOptions();

            try
            {
                configuration.Bind(globalOptions);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException("Invalid configuration provided", ex);
            }

            void UpdateIfNotSpecified(string key, string? value)
            {
                if (value == null || !string.IsNullOrEmpty(configuration[key]))
                    return;

                configuration[key] = value;
            }

            void UpdateExchangeOptions(string exchange, GlobalExchangeOptions globalOptions)
            {
                UpdateIfNotSpecified($"{exchange}:Rest:Proxy:Host", globalOptions.Proxy?.Host);
                UpdateIfNotSpecified($"{exchange}:Rest:Proxy:Port", globalOptions.Proxy?.Port.ToString());
                UpdateIfNotSpecified($"{exchange}:Rest:Proxy:Login", globalOptions.Proxy?.Login);
                UpdateIfNotSpecified($"{exchange}:Rest:Proxy:Password", globalOptions.Proxy?.Password);
                UpdateIfNotSpecified($"{exchange}:Socket:Proxy:Host", globalOptions.Proxy?.Host);
                UpdateIfNotSpecified($"{exchange}:Socket:Proxy:Port", globalOptions.Proxy?.Port.ToString());
                UpdateIfNotSpecified($"{exchange}:Socket:Proxy:Login", globalOptions.Proxy?.Login);
                UpdateIfNotSpecified($"{exchange}:Socket:Proxy:Password", globalOptions.Proxy?.Password);
                UpdateIfNotSpecified($"{exchange}:Rest:OutputOriginalData", globalOptions.OutputOriginalData?.ToString().ToLower());
                UpdateIfNotSpecified($"{exchange}:Socket:OutputOriginalData", globalOptions.OutputOriginalData?.ToString().ToLower());
                UpdateIfNotSpecified($"{exchange}:Rest:RequestTimeout", globalOptions.RequestTimeout?.ToString());
                UpdateIfNotSpecified($"{exchange}:Socket:RequestTimeout", globalOptions.RequestTimeout?.ToString());
                UpdateIfNotSpecified($"{exchange}:Rest:RateLimiterEnabled", globalOptions.RateLimiterEnabled?.ToString().ToLower());
                UpdateIfNotSpecified($"{exchange}:Socket:RateLimiterEnabled", globalOptions.RateLimiterEnabled?.ToString().ToLower());
                UpdateIfNotSpecified($"{exchange}:Rest:RateLimitingBehaviour", globalOptions.RateLimitingBehaviour?.ToString());
                UpdateIfNotSpecified($"{exchange}:Socket:RateLimitingBehaviour", globalOptions.RateLimitingBehaviour?.ToString());
                UpdateIfNotSpecified($"{exchange}:Rest:CachingEnabled", globalOptions.CachingEnabled?.ToString().ToLower());
                UpdateIfNotSpecified($"{exchange}:Socket:ReconnectPolicy", globalOptions.ReconnectPolicy?.ToString());
                UpdateIfNotSpecified($"{exchange}:Socket:ReconnectInterval", globalOptions.ReconnectInterval?.ToString());
                UpdateIfNotSpecified($"{exchange}:SocketClientLifeTime", socketClientLifetime?.ToString());
            }

            UpdateExchangeOptions("Aster", globalOptions);
            UpdateExchangeOptions("Backpack", globalOptions);
            UpdateExchangeOptions("Binance", globalOptions);
            UpdateExchangeOptions("BingX", globalOptions);
            UpdateExchangeOptions("Bitfinex", globalOptions);
            UpdateExchangeOptions("Bitget", globalOptions);
            UpdateExchangeOptions("Bitstamp", globalOptions);
            UpdateExchangeOptions("Bitvavo", globalOptions);
            UpdateExchangeOptions("Bitunix", globalOptions);
            UpdateExchangeOptions("BloFin", globalOptions);
            UpdateExchangeOptions("Bybit", globalOptions);
            UpdateExchangeOptions("Coinbase", globalOptions);
            UpdateExchangeOptions("CoinW", globalOptions);
            UpdateExchangeOptions("CoinGecko", globalOptions);
            UpdateExchangeOptions("CryptoCom", globalOptions);
            UpdateExchangeOptions("DeepCoin", globalOptions);
            UpdateExchangeOptions("GateIo", globalOptions);
            UpdateExchangeOptions("HTX", globalOptions);
            UpdateExchangeOptions("HyperLiquid", globalOptions);
            UpdateExchangeOptions("Kraken", globalOptions);
            UpdateExchangeOptions("Kucoin", globalOptions);
            UpdateExchangeOptions("LBank", globalOptions);
            UpdateExchangeOptions("Lighter", globalOptions);
            UpdateExchangeOptions("Mexc", globalOptions);
            UpdateExchangeOptions("OKX", globalOptions);
            UpdateExchangeOptions("Pionex", globalOptions);
            UpdateExchangeOptions("Polymarket", globalOptions);
            UpdateExchangeOptions("Tapbit", globalOptions);
            UpdateExchangeOptions("Toobit", globalOptions);
            UpdateExchangeOptions("Upbit", globalOptions);
            UpdateExchangeOptions("Weex", globalOptions);
            UpdateExchangeOptions("WhiteBit", globalOptions);
            UpdateExchangeOptions("XT", globalOptions);

            services.AddAster(configuration.GetSection("Aster"));
            services.AddBackpack(configuration.GetSection("Backpack"));
            services.AddBinance(configuration.GetSection("Binance"));
            services.AddBingX(configuration.GetSection("BingX"));
            services.AddBitfinex(configuration.GetSection("Bitfinex"));
            services.AddBitget(configuration.GetSection("Bitget"));
            services.AddBitstamp(configuration.GetSection("Bitstamp"));
            services.AddBitvavo(configuration.GetSection("Bitvavo"));
            services.AddBitunix(configuration.GetSection("Bitunix"));
            services.AddBloFin(configuration.GetSection("BloFin"));
            services.AddBybit(configuration.GetSection("Bybit"));
            services.AddCoinbase(configuration.GetSection("Coinbase"));
            services.AddCoinW(configuration.GetSection("CoinW"));
            services.AddCoinGecko(configuration.GetSection("CoinGecko"));
            services.AddCryptoCom(configuration.GetSection("CryptoCom"));
            services.AddDeepCoin(configuration.GetSection("DeepCoin"));
            services.AddGateIo(configuration.GetSection("GateIo"));
            services.AddHTX(configuration.GetSection("HTX"));
            services.AddHyperLiquid(configuration.GetSection("HyperLiquid"));
            services.AddKraken(configuration.GetSection("Kraken"));
            services.AddKucoin(configuration.GetSection("Kucoin"));
            services.AddLBank(configuration.GetSection("LBank"));
            services.AddLighter(configuration.GetSection("Lighter"));
            services.AddMexc(configuration.GetSection("Mexc"));
            services.AddOKX(configuration.GetSection("OKX"));
            services.AddPionex(configuration.GetSection("Pionex"));
            services.AddPolymarket(configuration.GetSection("Polymarket"));
            services.AddTapbit(configuration.GetSection("Tapbit"));
            services.AddToobit(configuration.GetSection("Toobit"));
            services.AddUpbit(configuration.GetSection("Upbit"));
            services.AddWeex(configuration.GetSection("Weex"));
            services.AddWhiteBit(configuration.GetSection("WhiteBit"));
            services.AddXT(configuration.GetSection("XT"));

            services.AddTransient<IExchangeRestClient>(_ => new ExchangeRestClient(globalOptions.EnabledExchanges, _));

            services.Add(new ServiceDescriptor(typeof(IExchangeSocketClient),
                x => new ExchangeSocketClient(globalOptions.EnabledExchanges, x),
                socketClientLifetime ?? ServiceLifetime.Singleton));

            services.AddTransient<IExchangeSharedApiClient>(
                serviceProvider => new ExchangeSharedApiClient(
                    serviceProvider.GetRequiredService<IExchangeRestClient>(),
                    serviceProvider.GetRequiredService<IExchangeSocketClient>(),
                    globalOptions.EnabledExchanges,
                    serviceProvider));

            services.AddTransient<IExchangeClientOrderBookFactory>(x => new ExchangeClientOrderBookFactory(globalOptions.EnabledExchanges, x));
            services.AddTransient<IExchangeOrderBookFactory>(x => new ExchangeOrderBookFactory(globalOptions.EnabledExchanges, x));
            services.AddTransient<IExchangeTrackerFactory>(x => new ExchangeTrackerFactory(globalOptions.EnabledExchanges, x));
            services.AddTransient<IExchangeUserClientProvider>(x => new ExchangeUserClientProvider(globalOptions.EnabledExchanges, x));
            return services;
        }
    }
}
