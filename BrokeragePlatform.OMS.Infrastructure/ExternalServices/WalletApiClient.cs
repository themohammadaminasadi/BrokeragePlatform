using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace BrokeragePlatform.OMS.Infrastructure.ExternalServices
{
    public class WalletApiClient : IWalletApiClient
    {
        private HttpClient _httpClient;

        public WalletApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<bool> Reserve(decimal orderPrice, Guid investorId)
        {
            var url = "v1/Wallet/Reserve" +
                $"&InvestorId={investorId}" + 
                $"?OrderPrice={orderPrice}";

            var Response = await _httpClient.GetAsync(url);

            return Response.IsSuccessStatusCode;
        }

        public async Task<bool> WalletEgilibility(Guid investorId)
        {
            var url = "v1/Wallet/WalletEgilibility" +
                $"&InvestorId={investorId}";

            var Response = await _httpClient.GetAsync(url);

            return Response.IsSuccessStatusCode;
        }
    }
}
