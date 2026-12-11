using BrokeragePlatform.Contracts.MarketData;
using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using BrokeragePlatform.MarketSimulator.Application.Dtos.Market;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using BrokeragePlatform.MarketSimulator.Infrastructure;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Xml.Schema;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Services
{
    public class SymbolService : ISymbolService
    {
        private AppllicationDbContext _context;
        private IMarketService _marketService;
        public SymbolService(AppllicationDbContext context,IMarketService marketService)
        {
            _context = context; 
            _marketService = marketService;
        }
        public async Task<bool> Add(List<GetSymbolResponse> items)
        {
            ArgumentNullException.ThrowIfNull(items);


            static string GetMarketCode(int marketId) =>
                marketId.ToString(System.Globalization.CultureInfo.InvariantCulture);

            var candidates = items
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.instrumentId) &&
                    !string.IsNullOrWhiteSpace(x.instrumentName) &&
                    !string.IsNullOrWhiteSpace(x.companyNamePersian) &&
                    !string.IsNullOrWhiteSpace(x.marketname) &&
                    x.marketid > 0 &&
                    x.LastPrice?.Value is not null &&
                    x.FromPrice > 0 &&
                    x.ToPrice >= x.FromPrice)
                .Select(x => new
                {
                    Item = x,
                    SymbolCode = x.instrumentId.Trim(),
                    MarketCode = GetMarketCode(x.marketid),
                    LastPrice = x.LastPrice!.Value!.Value
                })
                .DistinctBy(x => x.SymbolCode)
                .ToList();

            if (candidates.Count == 0)
                return false;

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var symbolCodes = candidates.Select(x => x.SymbolCode).ToList();

            var existingCodes = await _context.Symbols
                .Where(s => symbolCodes.Contains(s.Code))
                .Select(s => s.Code)
                .ToListAsync();

            var existingCodeSet = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);

            var newItems = candidates
                .Where(x => !existingCodeSet.Contains(x.SymbolCode))
                .ToList();

            if (newItems.Count == 0)
                return false;

            var marketCodes = newItems
                .Select(x => x.MarketCode)
                .Distinct()
                .ToList();

            var marketByCode = await _context.Markets
                .Where(m => marketCodes.Contains(m.Code))
                .ToDictionaryAsync(m => m.Code);

            foreach (var row in newItems.DistinctBy(x => x.MarketCode))
            {
                if (marketByCode.ContainsKey(row.MarketCode))
                    continue;

                var market = Market.CreateMarket(
                    code: row.MarketCode,
                    name: row.Item.marketname,
                    isActive: true);

                _context.Markets.Add(market);
                marketByCode.Add(row.MarketCode, market);
            }

            await _context.SaveChangesAsync();

            var symbolsWithDetails = newItems
                .Select(row =>
                {
                    var symbol = Symbol.Create(
                        code: row.SymbolCode,
                        name: row.Item.instrumentName,
                        marketId: marketByCode[row.MarketCode].Id,
                        status: row.Item.statename,
                        companyName: row.Item.companyNamePersian,
                        lastPrice: row.LastPrice);

                    return (Symbol: symbol, Item: row.Item);
                })
                .ToList();

            _context.Symbols.AddRange(symbolsWithDetails.Select(x => x.Symbol));

   
            await _context.SaveChangesAsync();

            var details = symbolsWithDetails.Select(row =>
                Symbol.CreateDetails(
                    fromPrice: row.Item.FromPrice,
                    toPrice: row.Item.ToPrice,
                    symbolId: row.Symbol.Id));

            _context.SymbolDetails.AddRange(details);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return true;
        }

        public async Task GeneratePricesAsync()
        {
            var Today = DateOnly.FromDateTime(DateTime.Now);

            var marketTradingSchedule = _marketService.Get(Today);

            if (marketTradingSchedule is null)
            {
                return;
            }
            if (marketTradingSchedule.IsHoliday)
            {
                return;
            }

            var symbols = await _context.Symbols
            .Include(x => x.SymbolDetails)
            .Include(x => x.Market)
                .ThenInclude(x => x.MarketSessions
                    .Where(s => s.TradingDate == Today))
            .Where(x =>
                x.Status == "مجاز" &&
                x.Market.IsActive)
            .ToListAsync();

            foreach (var symbol in symbols)
            {
                var marketSession = symbol.Market.MarketSessions
                .FirstOrDefault(x =>
                x.TradingDate == Today &&
                x.Status == MarketSessionStatus.Open);

                if (marketSession is null)
                    continue;

                var threshold = symbol.SymbolDetails.FirstOrDefault(x => x.IsActive);

                if (threshold is null)
                    continue;

                if (symbol.LastPrice <= 0)
                    continue;

                var changePercent =
                    (decimal)(Random.Shared.NextDouble() * 10 - 5);

                var newPriceDecimal =
                symbol.LastPrice * (1 + changePercent / 100);

                var newPrice = decimal.ToInt64(
                decimal.Round(
                  newPriceDecimal,
                  0,
                  MidpointRounding.AwayFromZero));

                if (newPrice < threshold.FromPrice ||
                    newPrice > threshold.ToPrice)
                {
                    continue;
                }
                
                symbol.UpdatePrice(newPrice);
            }
            await _context.SaveChangesAsync(); 
        }

        public async Task<List<SymbolDto>> GetAllAsync()
        {
            var countSymbol =  _context.Symbols.Count();
            Console.WriteLine($"---------tedad--------:{countSymbol}");
            return await _context.Symbols
            .Select(symbol => new SymbolDto
            {
                Id = symbol.Id,
                Name = symbol.Name,
                Code = symbol.Code,
                LastPrice = symbol.LastPrice,
                MarketId = symbol.MarketId,
                SymbolCompanyName = symbol.SymbolCompanyName,
                Status = symbol.Status,
                CreatAt = symbol.CreatAt,
                MarketName = symbol.Market.Name,
                MarketCode = symbol.Market.Code,
                Details = symbol.SymbolDetails.Select(x=>new SymbolDetailsDto
                {
                    FromPrice = x.FromPrice,
                    ToPrice = x.ToPrice,
                }).ToList()
            })
            .ToListAsync();
        }
    }
    }

