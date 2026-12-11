using BrokeragePlatform.Application.Contract;
using BrokeragePlatform.Application.Dtos.Symbols;
using BrokeragePlatform.Contracts.MarketData;
using BrokeragePlatform.Domain.Entities.Market;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Interfaces.Symbol
{
    public interface ISymbolService : ICustomService<BrokeragePlatform.Domain.Entities.Market.Symbol,int>
    {
        Task<int> Add(BrokeragePlatform.Domain.Entities.Market.Symbol item);
        Task<BrokeragePlatform.Domain.Entities.Market.Symbol?> GetAsync(int id);
        Task<BrokeragePlatform.Domain.Entities.Market.Symbol?> GetAsync(string code);
        Task<List<BrokeragePlatform.Domain.Entities.Market.Symbol>> GetAllAsync();
        Task<bool> Delete(int id);
        Task<int> AddSymbol(CreateSymbol item);
        Task<int> AddRange(List<SymbolDto> item);
        Task SyncSymbolsAsync(List<Contracts.MarketData.SymbolDto> items);
        Task<BrokeragePlatform.Domain.Entities.Market.Symbol?> GetSymbolByMarketSimulatorId(int id);
        Task<bool> ExistsSymbol(int id);
        Task<bool> ExistsSymbol(string code);
        Task<bool> IsActive(string code);
        Task<bool> IsRangePrice(decimal price,int id);    
        Task<bool> IsRangePrice(decimal price, string code);    

        Task<bool> IsActive(int id);
    }
}
