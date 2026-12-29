using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using BrokeragePlatform.OMS.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Infrastructure.ExternalServices
{
    public class ProfileApiClient : IProfileApiClient
    {
        private readonly HttpClient _httpClient;

        public ProfileApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<bool> ReserveQuantity(Guid investorId, int symbolId, long amount)
        {
            var url = $"v1/Profile/ReserveQuantity" +
                      $"InvestorId={investorId}" +
                      $"&SymbolId={symbolId}" +
                      $"&Amount={amount}";

            
            var Response = await _httpClient.GetAsync(url);

            return Response.IsSuccessStatusCode;
        }
    }
}
