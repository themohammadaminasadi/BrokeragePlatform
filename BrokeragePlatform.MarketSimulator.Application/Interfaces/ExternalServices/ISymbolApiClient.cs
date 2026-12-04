using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices.ExternalServices
{
    public interface ISymbolApiClient
    {
        public Task<List<GetSymbolResponse>> GetSymbols();
    }
}
