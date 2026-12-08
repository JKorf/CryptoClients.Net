using Aster.Net.Interfaces;
using Binance.Net.Interfaces;
using BingX.Net.Interfaces;
using Bitfinex.Net.Interfaces;
using Bitget.Net.Enums;
using Bitget.Net.Interfaces;
using Bitstamp.Net.Interfaces;
using Bitunix.Net.Interfaces;
using Bitvavo.Net.Interfaces;
using BloFin.Net.Interfaces;
using Bybit.Net.Interfaces;
using Coinbase.Net.Interfaces;
using CoinW.Net.Interfaces;
using CryptoClients.Net.Enums;
using CryptoClients.Net.Interfaces;
using CryptoClients.Net.OrderBook;
using CryptoCom.Net.Interfaces;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using DeepCoin.Net.Interfaces;
using GateIo.Net.Interfaces;
using HTX.Net.Interfaces;
using HyperLiquid.Net.Interfaces;
using Kraken.Net.Interfaces;
using Kucoin.Net.Interfaces;
using LBank.Net.Interfaces;
using Lighter.Net.Interfaces;
using Mexc.Net.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using OKX.Net.Interfaces;
using Pionex.Net.Interfaces;
using Polymarket.Net.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Toobit.Net.Interfaces;
using Upbit.Net.Interfaces;
using Weex.Net.Interfaces;
using WhiteBit.Net.Interfaces;
using XT.Net.Interfaces;

namespace CryptoClients.Net
{
    /// <inheritdoc />
    public class ExchangeClientOrderBookFactory : IExchangeClientOrderBookFactory
    {
        private HashSet<string>? _enabledExchanges;
        private IClientOrderBookFactory[] _factories;

        internal ExchangeClientOrderBookFactory(IEnumerable<string>? enabledExchanges, IServiceProvider serviceProvider)
        {
            _enabledExchanges = enabledExchanges == null ? null : new HashSet<string>(enabledExchanges, StringComparer.OrdinalIgnoreCase);
            var factories = serviceProvider.GetServices<IClientOrderBookFactory>();
            _factories = factories.Where(x => (_enabledExchanges ?? (IEnumerable<string>)Exchange.All).Contains(x.Exchange)).ToArray();
        }

        /// <inheritdoc />
        public IClientOrderBook[] Create(SharedSymbol symbol, int? targetDepth = null, IEnumerable<string>? exchanges = null, ExchangeParameters? exchangeParameters = null)
        {
            var result = new List<IClientOrderBook>();
            foreach(var exchange in exchanges ?? Exchange.All)
            {
                var book = Create(exchange, symbol, targetDepth, exchangeParameters);
                if (book != null)
                    result.Add(book);
            }

            return result.ToArray();
        }

        /// <inheritdoc />
        public IClientOrderBook? Create(string exchange, SharedSymbol symbol, int? targetDepth = null,  ExchangeParameters? exchangeParameters = null)
        {
            if (!IsEnabled(exchange))
                return null;

            var factory = _factories.SingleOrDefault(x => x.Exchange.Equals(exchange, StringComparison.InvariantCultureIgnoreCase));
            if (factory == null)
                return null;

            if (!factory.IsSupported(symbol.TradingMode))
                return null;

            int? bookDepth = null;
            if (targetDepth != null)
            {
                if (!factory.GetBestSupportedLevel(symbol.TradingMode, targetDepth.Value, true, out bookDepth))
                    return null;
            }

            return factory.Create(symbol, bookDepth, exchangeParameters);
        }

        private bool IsEnabled(string name) => _enabledExchanges == null || _enabledExchanges.Contains(name);
    }
}
