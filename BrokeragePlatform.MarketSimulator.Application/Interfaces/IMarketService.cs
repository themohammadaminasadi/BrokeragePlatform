using BrokeragePlatform.MarketSimulator.Application.Contract;
using BrokeragePlatform.MarketSimulator.Application.Dtos.Market;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface IMarketService : ICustomService<Market,int>
    {
        Task<int> Add(AddMarketRequest item);
        Task<MarketSession> GetByDay(DateOnly day);
        Task<Market?> GetAsync(int id);
        Task<List<Market>> GetAllAsync();
        Task<bool> Delete(int id);

        Task<Market?> GetByCodeAsync(string code);

        Task<bool> OpenMarket(OpenMarketRequest market);

        Task<bool> CloseMarket(int marketId, DateOnly day);

        Task<bool> Cancell(int marketId, DateOnly day);

        Task<bool> Suspended(int marketId, DateOnly day);

        Task<bool> GetByName(string name);

        Task GenerateMarketSessionsAsync();

        Task OpenMarketAsync();
        MarketTradingSchedule Get(DateOnly date);
    }
}
