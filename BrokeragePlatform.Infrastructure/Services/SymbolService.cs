using BrokeragePlatform.Application.Dtos.Symbols;
using BrokeragePlatform.Application.Interfaces.Symbol;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Services
{
    public class SymbolService : ISymbolService
    {
        private readonly AppllicationDbContext _context;

        public SymbolService(AppllicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> Add(Symbol item)
        {
            var symbol = Symbol.Create(item.Name,item.Code,item.MarketId,item.SymbolStatus);

            _context.Symbols.Add(symbol);

            var Result = await _context.SaveChangesAsync();


            return Result;

        }

        public async Task<int> AddSymbol(CreateSymbol item)
        {
            var s = Symbol.Create(item.Name, item.Code, item.MarketId, item.SymbolStatus);

            s.AddPriceThreshold(item.FromPrice, item.ToPrice);

            _context.Symbols.Add(s);

            var Result = await _context.SaveChangesAsync();


            return Result;
        }

        public async Task<bool> Delete(int id)
        {
            var Symbol = await _context.Symbols.FirstOrDefaultAsync(x => x.Id == id);
            if (Symbol is null) 
            {
                return false;
            }
            _context.Symbols.Remove(Symbol);

            await _context.SaveChangesAsync();  

            return true;
        }

        public async Task<List<Symbol>> GetAllAsync()
        {
            return await _context.Symbols.AsNoTracking().ToListAsync();
        }

        public async Task<Symbol?> GetAsync(int id)
        {
            var Symbol = await _context.Symbols.FirstOrDefaultAsync(x=>x.Id == id);

            if (Symbol is null)
                throw new Exception("نمادی پیدا نشد");

            return Symbol;
        }
    }
}
