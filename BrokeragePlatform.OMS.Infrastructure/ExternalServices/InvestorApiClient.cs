using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.ValueObjects;
using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;


namespace BrokeragePlatform.OMS.Infrastructure.ExternalServices
{
    public class InvestorApiClient : IInvestorApiClient
    {
        private readonly HttpClient _httpClient;

        public InvestorApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CheckOrderEligibilityAsync(Guid investorId, Guid? tradingAccountId)
        {
            var url =$"v1/TradingAccount/OrderEligibility" +
                        $"?InvestorId={investorId}" +
                        $"&TradingAccountId={tradingAccountId}";

            var response = await _httpClient.GetAsync(url);

            return response.IsSuccessStatusCode;
        }
    }
}
