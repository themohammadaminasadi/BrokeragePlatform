using BrokeragePlatform.Application.Contract;
using BrokeragePlatform.Domain.Entities.Portfolio;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application
{
    public interface IPortfolioService : ICustomService<Portfolio, Guid>
    {
        Task<Guid> Add(Portfolio item);

        Task<bool> Delete(Guid id);

        Task<List<Portfolio>> GetAllAsync();

         Task<Portfolio?> GetAsync(Guid id);

        Task<bool> UpdateByInvestorAsync(Guid investorId);

        Task<bool> ExistsByInvestor(Guid investorId);

        Task<Portfolio?> GetByInvestorIdAsync(Guid investorId);

        Task<long> ReserveQuantity(Guid investorId,int symbolId, long amount);

        Task<bool> UpdateReserveQuantity(Guid investorId, string symbolCode, decimal amount);
    }
}
