using BrokeragePlatform.Application;
using BrokeragePlatform.Domain.Entities.Portfolio;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Services
{
    public class PortfolioService : IPortfolioService
    {
        private readonly AppllicationDbContext _context;

        public PortfolioService(AppllicationDbContext context)
        {
            _context = context;
        }
        public Task<Guid> Add(Portfolio item)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsByInvestor(Guid investorId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Portfolio>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Portfolio?> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Portfolio?> GetByInvestorIdAsync(Guid investorId)
        {
            throw new NotImplementedException();
        }

        public async Task<long> ReserveQuantity(Guid investorId, int symbolId, long amount)
        {
            var portfolio = _context.Portfolios.FirstOrDefault(p => p.InvestorId == investorId);

            if (portfolio == null)
            {
                throw new Exception("Portfolio not found for the given investor.");
            }

            portfolio.ReserveAsset(symbolId, amount);

            var result = await _context.SaveChangesAsync();
            
            return result;
        }

        public Task<bool> UpdateByInvestorAsync(Guid investorId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateReserveQuantity(Guid investorId, string symbolCode, decimal amount)
        {
            throw new NotImplementedException();
        }
    }
}
