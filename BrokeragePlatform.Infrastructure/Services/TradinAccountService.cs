using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BrokeragePlatform.Infrastructure.Services
{
    internal class TradinAccountService : ITradingAccountService
    {
        private readonly AppllicationDbContext _context;
        public TradinAccountService(AppllicationDbContext context)
        {
            _context = context;
        }
        public async Task<TradingAccount?> GetAsync(Guid InvestorId)
        {
            return await _context.TradingAccounts.FirstOrDefaultAsync(x=>x.Investor.Id == InvestorId);
        }
    }
}
