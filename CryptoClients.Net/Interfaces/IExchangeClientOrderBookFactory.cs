using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoClients.Net.Interfaces
{
    /// <summary>
    /// Client order book factory 
    /// </summary>
    public interface IExchangeClientOrderBookFactory
    {
        /// <summary>
        /// Create new order books for the given symbol and exchanges. If no exchanges are provided, all enabled exchanges will be used.
        /// </summary>
        /// <param name="symbol">Symbol for which to create the order books</param>
        /// <param name="targetDepth">The target depth for the books. Will select the best supported level for each exchange</param>
        /// <param name="exchanges">The exchanges to create books for</param>
        /// <param name="exchangeParameters">Additional exchange specific parameters</param>
        IClientOrderBook[] Create(SharedSymbol symbol, int? targetDepth = null, IEnumerable<string>? exchanges = null, ExchangeParameters? exchangeParameters = null);

        /// <summary>
        /// Create a new order book for the given symbol and exchange.
        /// </summary>
        /// <param name="exchange">Exchange to create the book for</param>
        /// <param name="symbol">Symbol for which to create the order book</param>
        /// <param name="targetDepth">The target depth for the books. Will select the best supported level for each exchange</param>
        /// <param name="exchangeParameters">Additional exchange specific parameters</param>
        IClientOrderBook? Create(string exchange, SharedSymbol symbol, int? targetDepth = null, ExchangeParameters? exchangeParameters = null);
    }
}
