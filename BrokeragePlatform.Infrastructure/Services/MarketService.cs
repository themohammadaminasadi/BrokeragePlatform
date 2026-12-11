using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Services
{
    public class MarketService : IMarketService
    {
        private readonly AppllicationDbContext _context;

        public MarketService(AppllicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Add(Market item)
        {
            var market = Market.CreateMarket(0,item.Code, item.Name, item.IsActive);

            _context.Markets.Add(market);

            var Id = await _context.SaveChangesAsync();

            return Id;
        }
        public async Task<bool> Delete(int id)
        {
            var Market = await _context.Markets.FirstOrDefaultAsync(x => x.Id == id);

            if(Market is null)
                return false;

            _context.Markets.Remove(Market);

            return true;
        }
        public async Task<List<Market>> GetAllAsync()
        {
            return await _context.Markets.AsNoTracking().ToListAsync();
        }
        public async Task<Market?> GetAsync(int id)
        {
            var MarketSingle = await _context.Markets.AsNoTracking().FirstOrDefaultAsync(x=>x.Id == id);
            if (MarketSingle is null)
                throw new Exception("بازاری وجود ندارد");

            return MarketSingle;
        }
     
    }
}
