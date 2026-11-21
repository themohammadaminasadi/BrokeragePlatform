using BrokeragePlatform.OMS.Application.Dtos.ExternalDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Interfaces.ExternalServices
{
    public interface ISymbolApiClient
    {
        public Task<bool> CheckSymbolEligibility(decimal price, string symbolCode);

        public Task<GetSymbolResponse?> GetWithCode(string code);
    }
}
