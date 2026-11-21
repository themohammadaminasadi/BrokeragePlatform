using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Interfaces.ExternalServices
{
    public interface IInvestorApiClient
    {
        Task<bool> CheckOrderEligibilityAsync(Guid investorId, Guid? tradingAccountId);  

        
    }
}
