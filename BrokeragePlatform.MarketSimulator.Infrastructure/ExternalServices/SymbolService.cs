using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices.ExternalServices;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.ExternalServices
{
    public class SymbolService : ISymbolApiClient
    {
        private readonly HttpClient _httpClient;

        public SymbolService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<GetSymbolResponse>> GetSymbols()
        {
            var url = $"https://webgw.tse.ir/InstrumentProvider/api/v1/MarketWatch/MarketWatchCash/fa";

            var json = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(json);

            var items = document.RootElement
                .GetProperty("Items")
                .Deserialize<List<GetSymbolResponse>>();

            

            return items ?? new List<GetSymbolResponse>();
        }
    }
}
