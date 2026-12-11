using BrokeragePlatform.Application.Dtos.Symbols;
using BrokeragePlatform.Application.Interfaces.Symbol;
using BrokeragePlatform.Contracts.MarketData;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Domain.Enums.Symbol;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using System.Xml.Schema;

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
            var symbol = Symbol.Create(item.Name, item.Code, item.MarketId, item.SymbolStatus, item.MarketSimulatorSymbolId, item.CompanyName,item.LastPrice);

            _context.Symbols.Add(symbol);

            var Result = await _context.SaveChangesAsync();


            return Result;

        }

        public async Task<List<int>> AddRange(List<SymbolDto> items)
        {
            var NewSymbol = new List<Symbol>(items.Count);
            foreach (var item in items)
            {

                if(Enum.TryParse<Domain.Enums.Symbol.SymbolStatus>(item.Status,ignoreCase:true, out var status) || 
                    Enum.IsDefined(typeof(Domain.Enums.Symbol.SymbolStatus), item.Status))
                {
                    throw new Exception("وضعیت نماد معتبر نمی باشد");
                }
                NewSymbol.Add(Symbol.Create(
                   item.Name,
                   item.Code, item.MarketId,
                   symbolStatus: status,
                   item.Id,
                   item.SymbolCompanyName,
                   item.LastPrice));
            }


            _context.Symbols.AddRange(NewSymbol);
            var Result = await _context.SaveChangesAsync();
            return NewSymbol.Select(x=>x.Id).ToList();
        }

        public async Task<int> AddSymbol(CreateSymbol item)
        {
            var s = Symbol.Create(item.Name, item.Code, item.MarketId, item.SymbolStatus,item.MarketSimulatorSymbolId,item.CompanyName,item.lastPrice);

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

        public async Task<bool> ExistsSymbol(int id)
        {
            return await _context.Symbols.AnyAsync(x => x.Id == id);
        }

        public async Task<bool> ExistsSymbol(string code)
        {
            return await _context.Symbols.AnyAsync(x => x.Code == code);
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

        public async Task<Symbol?> GetAsync(string code)
        {
            return await _context.Symbols.FirstOrDefaultAsync(x=>x.Code == code)
                ??throw new Exception("نماد مورد نظر وجود ندارد ");
        }

        public async Task<Symbol?> GetSymbolByMarketSimulatorId(int id)
        {
            return await _context.Symbols.FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<bool> IsActive(int id)
        {
            return await _context.Symbols.AnyAsync(x=>x.Id == id && x.SymbolStatus == Domain.Enums.Symbol.SymbolStatus.Actived);
        }

        public async Task<bool> IsActive(string code)
        {
            return await _context.Symbols.AnyAsync(x => x.Code== code && x.SymbolStatus == Domain.Enums.Symbol.SymbolStatus.Actived);
        }

        public async Task<bool> IsRangePrice(decimal price, int id)
        {
            return await _context.Symbols
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SelectMany(s => s.SymbolDetails)
                .AnyAsync(p => price >= p.FromPrice && price <= p.ToPrice);
        }

        public async Task<bool> IsRangePrice(decimal price, string code)
        {
            return await _context.Symbols
                .AsNoTracking()
                .Where(x => x.Code == code)
                .SelectMany(x=>x.SymbolDetails)
                .AnyAsync(p => price >= p.FromPrice && price <= p.ToPrice);
        }

        private SymbolStatus MapStatus(string status)
        {
            if (!Enum.TryParse<SymbolStatus>(
                status,
                true,
                out var result))
            {
                throw new Exception($"Invalid Symbol Status: {status}");
            }

            return result;
        }

        public async Task SyncSymbolsAsync(List<SymbolDto> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. دریافت MarketCodeهای یکتا
                var marketCodes = items
                    .Select(x => x.MarketCode)
                    .Distinct()
                    .ToList();

                // 2. پیدا کردن Marketهای موجود در دیتابیس
                var marketByCode = await _context.Markets
                    .Where(m => marketCodes.Contains(m.Code))
                    .ToDictionaryAsync(m => m.Code);

                // 3. ساخت Marketهایی که هنوز در دیتابیس وجود ندارند
                foreach (var row in items.DistinctBy(x => x.MarketCode))
                {
                    if (marketByCode.ContainsKey(row.MarketCode))
                        continue;

                    var market = Market.CreateMarket(
                        marketIdMarketSimulator: row.MarketId,
                        code: row.MarketCode,
                        name: row.MarketName,
                        isActive: true);

                    _context.Markets.Add(market);

                    marketByCode.Add(row.MarketCode, market);
                }

                await _context.SaveChangesAsync();

                // 4. جلوگیری از درج مجدد نمادهایی که قبلاً وجود دارند
                var symbolCodes = items
                    .Select(x => x.Code)
                    .Distinct()
                    .ToList();

                var existingSymbolCodes = await _context.Symbols
                    .Where(s => symbolCodes.Contains(s.Code))
                    .Select(s => s.Code)
                    .ToListAsync();

                // 5. ساخت Symbolها و نگه داشتن اطلاعات محدوده قیمت کنار آن‌ها
                var symbolsWithDetails = items
    .DistinctBy(x => x.Code)
    .Where(row => !existingSymbolCodes.Contains(row.Code))
    .Select(row =>
    {
        var market = marketByCode[row.MarketCode];

        var symbol = Symbol.Create(
            name: row.Name,
            code: row.Code,
            marketId: market.Id,
            symbolStatus: MapStatus(row.Status),
            marketSimulatorSymbolId: row.Id,
            companyName: row.SymbolCompanyName,
            lastPrice: row.LastPrice);

        return new
        {
            Symbol = symbol,
            Details = row.Details
        };
    })
    .ToList();
                // 6. ذخیره Symbolها
                _context.Symbols.AddRange(
                    symbolsWithDetails.Select(x => x.Symbol));

                await _context.SaveChangesAsync();

                // 7. ساخت SymbolDetails با استفاده از Id تولیدشده توسط دیتابیس
                var details = symbolsWithDetails
                .SelectMany(item => item.Details.Select(detail =>
                    Symbol.CreateDetails(
                        toPrice: detail.ToPrice,
                        fromPrice: detail.FromPrice,
                        symbol: item.Symbol)))
                .ToList();

                // 8. ذخیره جزئیات قیمت
                _context.SymbolDetails.AddRange(details);

                await _context.SaveChangesAsync();

                // 9. ثبت نهایی تراکنش
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        Task<int> ISymbolService.AddRange(List<SymbolDto> item)
        {
            throw new NotImplementedException();
        }
    }
}
