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
            var markets = items
                .DistinctBy(x => x.marketid)
                .ToList();

            var newMarket = markets.Select(x => Market.CreateMarket("", x.marketname, true)).ToList();

             _context.Markets.AddRange(newMarket);

            await _context.SaveChangesAsync();

            var instrumentIds = items
               .Select(x => x.instrumentId)
               .Distinct()
               .ToList();

            foreach (var item in items)
            {
                var symbol =
                Symbol.Create(item.instrumentName, item.instrumentId, item.marketid,
                    item.statename, item.companyNamePersian);

                
                
                _context.Symbols.Add(symbol);

                await _context.SaveChangesAsync();

                //Add Symbol Details

                

                _context.Symbols.Add(symbol);

                var details = Symbol.CreateDetails(
                    item.FromPrice,
                    item.ToPrice,
                    symbol.Id
                );

                _context.SymbolDetails.Add(details);

                
            }

            await _context.SaveChangesAsync();

            var result = await _context.SaveChangesAsync();

            return result > 0;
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
                CreatAt = symbol.CreatAt
            })
            .ToListAsync();
        }
    }
    }

