using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface IOrderBookService
    {
        Task<OrderBook?> Get(int symbolId, int marketId);    

        Task Create(OrderBook orderBook); 
    }
}
