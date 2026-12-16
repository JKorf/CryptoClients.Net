using Binance.Net;
using Binance.Net.Clients;
using Binance.Net.Interfaces;
using Binance.Net.Interfaces.Clients;
using Binance.Net.SymbolOrderBooks;
using Bybit.Net;
using Bybit.Net.Clients;
using Bybit.Net.Interfaces;
using Bybit.Net.Interfaces.Clients;
using Bybit.Net.Interfaces.Clients.V5;
using Bybit.Net.SymbolOrderBooks;
using CryptoClients.Net.Enums;
using CryptoClients.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoClients.Net.UnitTests
{
    public class ExchangeRestClientInitializationTests
    {
        private sealed class TrackingRestClient(Action onSharedAccess) : BybitRestClient, IBybitRestClient
        {
            IBybitRestClientApi IBybitRestClient.V5Api
            {
                get
                {
                    onSharedAccess();
                    return V5Api;
                }
            }
        }

        private sealed class TrackingSocketClient(Action onSharedAccess) : BybitSocketClient, IBybitSocketClient
        {
            IBybitSocketClientInverseApi IBybitSocketClient.V5InverseApi
            {
                get
                {
                    onSharedAccess();
                    return V5InverseApi;
                }
            }
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public void NativeAndSharedClientsInitializeIndependently(bool socket, bool failShared)
        {
            var nativeCalls = 0;
            var sharedCalls = 0;
            void OnSharedAccess()
            {
                Interlocked.Increment(ref sharedCalls);
                if (failShared)
                    throw new InvalidOperationException("Shared initialization failed");
            }

            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Bybit]);
            services.AddTransient<IBybitRestClient>(_ =>
            {
                Interlocked.Increment(ref nativeCalls);
                return new TrackingRestClient(OnSharedAccess);
            });
            services.AddTransient<IBybitSocketClient>(_ =>
            {
                Interlocked.Increment(ref nativeCalls);
                return new TrackingSocketClient(OnSharedAccess);
            });

            using var provider = services.BuildServiceProvider();
            var rest = provider.GetRequiredService<IExchangeRestClient>();
            var sockets = provider.GetRequiredService<IExchangeSocketClient>();
            object Native() => socket ? sockets.Bybit : rest.Bybit;
            ISharedClient Shared() => (socket
                ? sockets.GetExchangeSharedClients(Exchange.Bybit)
                : rest.GetExchangeSharedClients(Exchange.Bybit)).First();

            Assert.That(rest.TotalRequestsMade, Is.Zero);
            Assert.That(sockets.CurrentConnections, Is.Zero);
            Assert.That(nativeCalls, Is.Zero);

            var clients = new object[16];
            Parallel.For(0, clients.Length, i => clients[i] = Native());
            Assert.That(clients, Is.All.SameAs(clients[0]));
            Assert.That(nativeCalls, Is.EqualTo(1));
            Assert.That(rest.TotalRequestsMade, Is.Zero);
            Assert.That(sockets.CurrentConnections, Is.Zero);
            Assert.That(sharedCalls, Is.Zero);

            if (failShared)
            {
                Assert.Throws<InvalidOperationException>(() => Shared());
                Assert.Throws<InvalidOperationException>(() => Shared());
            }
            else
            {
                var shared = new ISharedClient[16];
                Parallel.For(0, shared.Length, i => shared[i] = Shared());
                Assert.That(shared, Is.All.SameAs(shared[0]));
            }

            Assert.That(Native(), Is.SameAs(clients[0]));
            Assert.That(sharedCalls, Is.EqualTo(1));
            Assert.That(nativeCalls, Is.EqualTo(1));
        }

        [Test]
        public void ResolvingAggregateClientDoesNotResolveExchangeClients()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBinanceRestClient>(_ =>
            {
                binanceCreated++;
                return new BinanceRestClient();
            });
            services.AddTransient<IBybitRestClient>(_ =>
            {
                bybitCreated++;
                return new BybitRestClient();
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<IExchangeRestClient>();

            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);

            Assert.That(client.Binance, Is.Not.Null);
            Assert.That(client.GetSpotTickerClient(Exchange.Binance), Is.Not.Null);
            Assert.That(binanceCreated, Is.EqualTo(1));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void DisabledExchangeIsExcludedAndDirectAccessThrows()
        {
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBybitRestClient>(_ =>
            {
                bybitCreated++;
                return new BybitRestClient();
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<IExchangeRestClient>();

            Assert.That(client.GetExchangeSharedClients(Exchange.Bybit), Is.Empty);
            var exception = Assert.Throws<InvalidOperationException>(() => _ = client.Bybit);
            Assert.That(exception!.Message, Does.Contain(nameof(Models.GlobalExchangeOptions.EnabledExchanges)));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public async Task FilteredAggregateRestRequestDoesNotResolveUnrequestedClients()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients();
            services.AddTransient<IBinanceRestClient>(_ =>
            {
                binanceCreated++;
                return new BinanceRestClient();
            });
            services.AddTransient<IBybitRestClient>(_ =>
            {
                bybitCreated++;
                return new BybitRestClient();
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<IExchangeRestClient>();

            var result = await client.GetSpotTickersAsync(new GetTickersRequest(), []);

            Assert.That(result, Is.Empty);
            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void ResolvingAggregateSocketClientDoesNotResolveExchangeClients()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddSingleton<IBinanceSocketClient>(_ =>
            {
                binanceCreated++;
                return new BinanceSocketClient();
            });
            services.AddSingleton<IBybitSocketClient>(_ =>
            {
                bybitCreated++;
                return new BybitSocketClient();
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<IExchangeSocketClient>();

            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);

            Assert.That(client.Binance, Is.Not.Null);
            Assert.That(client.GetTickerClient(CryptoExchange.Net.SharedApis.TradingMode.Spot, Exchange.Binance), Is.Not.Null);
            Assert.That(binanceCreated, Is.EqualTo(1));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public async Task DisabledSocketExchangeIsExcludedAndDirectAccessThrows()
        {
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddSingleton<IBybitSocketClient>(_ =>
            {
                bybitCreated++;
                return new BybitSocketClient();
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<IExchangeSocketClient>();

            Assert.That(client.GetExchangeSharedClients(Exchange.Bybit), Is.Empty);
            await client.UnsubscribeAllAsync();
            var exception = Assert.Throws<InvalidOperationException>(() => _ = client.Bybit);
            Assert.That(exception!.Message, Does.Contain(nameof(Models.GlobalExchangeOptions.EnabledExchanges)));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public async Task FilteredAggregateSocketRequestDoesNotResolveUnrequestedClients()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients();
            services.AddSingleton<IBinanceSocketClient>(_ =>
            {
                binanceCreated++;
                return new BinanceSocketClient();
            });
            services.AddSingleton<IBybitSocketClient>(_ =>
            {
                bybitCreated++;
                return new BybitSocketClient();
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<IExchangeSocketClient>();

            var result = await client.SubscribeToTickerUpdatesAsync(
                new SubscribeTickerRequest(new SharedSymbol(TradingMode.Spot, "BTC", "USDT")),
                _ => { },
                []);

            Assert.That(result, Is.Empty);
            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void ResolvingOrderBookFactoryDoesNotResolveExchangeFactories()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBinanceOrderBookFactory>(x =>
            {
                binanceCreated++;
                return new BinanceOrderBookFactory(x);
            });
            services.AddTransient<IBybitOrderBookFactory>(x =>
            {
                bybitCreated++;
                return new BybitOrderBookFactory(x);
            });

            using var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IExchangeOrderBookFactory>();

            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);

            var firstFactory = factory.Binance;
            var secondFactory = factory.Binance;
            Assert.That(firstFactory, Is.Not.Null);
            Assert.That(secondFactory, Is.SameAs(firstFactory));
            Assert.That(binanceCreated, Is.EqualTo(1));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void DisabledOrderBookFactoryIsExcludedAndDirectAccessThrows()
        {
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBybitOrderBookFactory>(x =>
            {
                bybitCreated++;
                return new BybitOrderBookFactory(x);
            });

            using var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IExchangeOrderBookFactory>();

            var exception = Assert.Throws<InvalidOperationException>(() => _ = factory.Bybit);
            Assert.That(exception!.Message, Does.Contain(nameof(Models.GlobalExchangeOptions.EnabledExchanges)));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void ResolvingTrackerFactoryDoesNotResolveExchangeFactories()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBinanceTrackerFactory>(x =>
            {
                binanceCreated++;
                return new BinanceTrackerFactory(x);
            });
            services.AddTransient<IBybitTrackerFactory>(x =>
            {
                bybitCreated++;
                return new BybitTrackerFactory(x);
            });

            using var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IExchangeTrackerFactory>();

            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);

            var firstFactory = factory.Binance;
            var secondFactory = factory.Binance;
            Assert.That(firstFactory, Is.Not.Null);
            Assert.That(secondFactory, Is.SameAs(firstFactory));
            Assert.That(binanceCreated, Is.EqualTo(1));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void DisabledTrackerFactoryIsExcludedAndDirectAccessThrows()
        {
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBybitTrackerFactory>(x =>
            {
                bybitCreated++;
                return new BybitTrackerFactory(x);
            });

            using var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IExchangeTrackerFactory>();

            Assert.That(factory.CreateUserSpotDataTracker(Exchange.Bybit), Is.Null);
            var exception = Assert.Throws<InvalidOperationException>(() => _ = factory.Bybit);
            Assert.That(exception!.Message, Does.Contain(nameof(Models.GlobalExchangeOptions.EnabledExchanges)));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void ResolvingUserClientProviderDoesNotResolveExchangeProvidersOrClients()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBinanceUserClientProvider>(_ =>
            {
                binanceCreated++;
                return new BinanceUserClientProvider();
            });
            services.AddTransient<IBybitUserClientProvider>(_ =>
            {
                bybitCreated++;
                return new BybitUserClientProvider();
            });

            using var serviceProvider = services.BuildServiceProvider();
            var provider = serviceProvider.GetRequiredService<IExchangeUserClientProvider>();
            var restClient = provider.GetRestClient("user");
            var socketClient = provider.GetSocketClient("user");

            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);

            Assert.That(restClient.Binance, Is.Not.Null);
            Assert.That(socketClient.Binance, Is.Not.Null);
            Assert.That(binanceCreated, Is.EqualTo(1));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void ResolvingUserSharedApiClientDoesNotResolveExchangeProvidersOrClients()
        {
            var binanceCreated = 0;
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBinanceUserClientProvider>(_ =>
            {
                binanceCreated++;
                return new BinanceUserClientProvider();
            });
            services.AddTransient<IBybitUserClientProvider>(_ =>
            {
                bybitCreated++;
                return new BybitUserClientProvider();
            });

            using var serviceProvider = services.BuildServiceProvider();
            var provider = serviceProvider.GetRequiredService<IExchangeUserClientProvider>();
            var firstClient = provider.GetSharedApiClient("user");
            var secondClient = provider.GetSharedApiClient("user");

            Assert.That(binanceCreated, Is.Zero);
            Assert.That(bybitCreated, Is.Zero);

            Assert.That(firstClient.Binance, Is.Not.Null);
            Assert.That(secondClient.Binance, Is.Not.Null);
            Assert.That(binanceCreated, Is.EqualTo(1));
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void UserSharedApiClientCapabilityDiscoveryOnlyResolvesEnabledExchanges()
        {
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBybitUserClientProvider>(_ =>
            {
                bybitCreated++;
                return new BybitUserClientProvider();
            });

            using var serviceProvider = services.BuildServiceProvider();
            var provider = serviceProvider.GetRequiredService<IExchangeUserClientProvider>();
            var client = provider.GetSharedApiClient("user");

            var capabilities = client.GetCapabilities<IGetTicker>(TradingMode.Spot);

            Assert.That(capabilities, Is.Not.Empty);
            Assert.That(capabilities, Has.All.Property(nameof(SharedCapabilityResolution<IGetTicker>.Exchange)).EqualTo(Exchange.Binance));
            Assert.That(client.GetClient(Exchange.Bybit), Is.Null);
            Assert.That(bybitCreated, Is.Zero);
        }

        [Test]
        public void DisabledUserClientProviderIsExcludedWithoutBeingResolved()
        {
            var bybitCreated = 0;
            var services = new ServiceCollection();
            services.AddCryptoClients(options => options.EnabledExchanges = [Exchange.Binance]);
            services.AddTransient<IBybitUserClientProvider>(_ =>
            {
                bybitCreated++;
                return new BybitUserClientProvider();
            });

            using var serviceProvider = services.BuildServiceProvider();
            var provider = serviceProvider.GetRequiredService<IExchangeUserClientProvider>();
            var restClient = provider.GetRestClient("user");

            Assert.That(restClient.GetExchangeSharedClients(Exchange.Bybit), Is.Empty);
            provider.ClearUserClients("user", Exchange.Bybit);
            var exception = Assert.Throws<InvalidOperationException>(() => _ = restClient.Bybit);
            Assert.That(exception!.Message, Does.Contain(nameof(Models.GlobalExchangeOptions.EnabledExchanges)));
            Assert.That(bybitCreated, Is.Zero);
        }

    }
}
