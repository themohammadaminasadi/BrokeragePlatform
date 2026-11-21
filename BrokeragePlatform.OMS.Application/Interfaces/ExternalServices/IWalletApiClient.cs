using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Interfaces.ExternalServices
{
    public interface IWalletApiClient
    {
        public Task<bool> WalletEgilibility(Guid investorId);

        public Task<bool> Reserve(decimal orderPrice , Guid investorId);
    }
}
