using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Services
{
    public class OrderBookService : IOrderBookService
    {
        private readonly AppllicationDbContext _context;

        public OrderBookService(AppllicationDbContext context)
        {
            _context = context;
        }

        public async Task Create(OrderBook orderBook)
        {
            _context.OrderBooks.Add(orderBook);

            await _context.SaveChangesAsync();
        }

        public async Task<OrderBook?> Get(int symbolId, int marketId)
        {
            return await _context.OrderBooks.FirstOrDefaultAsync(x => x.SymbolId == symbolId && x.MarketId == marketId) ??
                throw new Exception("");  
        }
    }
}
