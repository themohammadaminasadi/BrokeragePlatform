using BrokeragePlatform.Application.Contract;
using BrokeragePlatform.Domain.Entities.Investors;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Interfaces
{
    public interface ITradingAccountService 
    {
        public Task<TradingAccount?> GetAsync(Guid InvestorId);

        
    }
}
