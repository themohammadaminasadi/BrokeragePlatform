using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Interfaces.Wallet
{
    public interface IWalletService
    {
        Task<bool> IsActive(Guid investorId);
        Task<bool> HasBalance(Guid investorId, decimal price);
        Task<decimal> AvailableBalance(Guid investorId);
        Task<Domain.Entities.Wallet.Wallet> Get(Guid InvestorId);
        Task<decimal> UpdateReserveBalance(Guid investorId, decimal price); 
    }
}
