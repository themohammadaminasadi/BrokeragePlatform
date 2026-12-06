using BrokeragePlatform.Contracts.MarketData;
using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface ISymbolService
    {
        public Task<bool> Add(List<GetSymbolResponse> items);

        public Task GeneratePricesAsync();


        Task<List<SymbolDto>> GetAllAsync();
    }
}
