using BrokeragePlatform.OMS.Application.Dtos.ExternalDtos;
using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace BrokeragePlatform.OMS.Infrastructure.ExternalServices
{
    public class SymbolApiClient : ISymbolApiClient
    {
        private HttpClient _httpClient;

        public SymbolApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CheckSymbolEligibility(decimal price, string symbolCode)
        {
            var url = "v1/Symbol/SymbolEligibility" +
                   $"?Code={Uri.EscapeDataString(symbolCode)}" +
                $"&Price={price}";

            var Response = await _httpClient.GetAsync(url);

            return Response.IsSuccessStatusCode;
        }

        public async Task<GetSymbolResponse?> GetWithCode(string code)
        {
            var url = "v1/Symbol/GetWithCode" +
                   $"?Code={Uri.EscapeDataString(code)}";

            var Response = await _httpClient.GetAsync(url);

            Response.EnsureSuccessStatusCode();

            return await Response.Content.ReadFromJsonAsync<GetSymbolResponse>();
        }
    }
}
