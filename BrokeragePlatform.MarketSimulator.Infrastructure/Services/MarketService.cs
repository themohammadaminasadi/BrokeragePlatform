using BrokeragePlatform.Domain.Entities;
using BrokeragePlatform.MarketSimulator.Application.Contract;
using BrokeragePlatform.MarketSimulator.Application.Dtos.Market;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Quartz.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Services
{
    public class MarketService : IMarketService
    {
        private AppllicationDbContext _context;
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly MarketJobScheduler _marketJobScheduler;
        public MarketService(MarketJobScheduler marketJobScheduler,ISchedulerFactory schedulerFactory,AppllicationDbContext context)
        {
            _context = context; 
            _schedulerFactory = schedulerFactory;
            _marketJobScheduler = marketJobScheduler;
        }
        public async Task<int> Add(AddMarketRequest item)
        {
            if (item is null)
            {
                throw new Exception("نام مارکت نمیتواند خالی باشد");
            }

            var market = Market.CreateMarket(item.Code, item.Name, item.IsActive);

            _context.Markets.Add(market);

            var Result = await _context.SaveChangesAsync();  

            return Result;
        }

        public Task<int> Add(Market item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Cancell(int marketId, DateOnly day)
        {
            var market = await GetAsync(marketId);

            if (market is null)
            {
                return false;
            }

            market.CancelledMarket(day);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CloseMarket(int marketId,DateOnly day)
        {
            var market = await _context.Markets.
                FirstOrDefaultAsync(x => x.Id == marketId);

            if (market is null)
            {
                return false;
            }

            market.CloseMarket(day);

            await _context.SaveChangesAsync();

            return true;
        }

        public Task<bool> CloseMarket(DateOnly day)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Delete(int id)
        {
            var Market = await _context.Markets.FirstOrDefaultAsync(x=> x.Id == id); 
            if (Market is null) 
                return false;   

            _context.Markets.Remove(Market);
            await _context.SaveChangesAsync();
            return true;
        }

        public MarketTradingSchedule Get(DateOnly date) 
        {
            return _context.MarketTradingSchedules
                .FirstOrDefault(x => x.Date == date);
        }

        private async Task ScheduleOpenMarketJobAsync(
        DateOnly tradingDate,
        TimeOnly openTime)
        {
            var scheduler = await _schedulerFactory.GetScheduler();

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");

            // ترکیب تاریخ معاملاتی و ساعت شروع بازار
            var localDateTime = tradingDate.ToDateTime(openTime);

            // تبدیل ساعت تهران به UTC
            var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(
                localDateTime,
                timeZone);

            var startAt = new DateTimeOffset(
                utcDateTime,
                TimeSpan.Zero);

            var jobKey = new JobKey("OpenMarketJob");

            var triggerKey = new TriggerKey(
                $"OpenMarketTrigger-{tradingDate:yyyyMMdd}");

            var trigger = TriggerBuilder.Create()
                .WithIdentity(triggerKey)
                .ForJob(jobKey)
                .StartAt(startAt)
                .Build();

            await scheduler.ScheduleJob(trigger);
        }

        public async Task GenerateMarketSessionsAsync()
        {
            var Today = DateOnly.FromDateTime(DateTime.Now);

            var Schedule = Get(Today);

            if (Schedule is null)
                return;

            if (Schedule.IsHoliday)
            {
                return;
            }

            var Markets = _context.Markets
                .Include(x => x.MarketSessions)
                .FirstOrDefault(x => x.IsActive);

            if (Markets is null)
            {
                return;
            }

            if (_context.MarketSessions.Any(x=>x.TradingDate == Today))
            {
                return;
            }

            Markets.CreateMarketSession(Today, new TimeOnly(9,0), new TimeOnly(12, 30));


            var Random = new Random();

            var RandomMinutes = Random.Next(0, 11);

            TimeOnly OpenTime = new TimeOnly(9, RandomMinutes);

            Markets.OpenMarket(Today, OpenTime);

            await _context.SaveChangesAsync();

            await ScheduleOpenMarketJobAsync(Today, OpenTime);

        }


        public async Task<List<Market>> GetAllAsync()
        {
            return await _context.Markets.ToListAsync();
        }

        public async Task<Market?> GetAsync(int id)
        {
            return await _context.Markets.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Market?> GetByCodeAsync(string code)
        {
           return await _context.Markets.FirstOrDefaultAsync(x=>x.Code == code);
        }

        public Task<MarketSession> GetByDay(DateOnly day)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> GetByName(string name)
        {
            return await _context.Markets.AnyAsync(x => x.Name == name);
        }

        public async Task<bool> OpenMarket(OpenMarketRequest market)
        {
            var marketSession = Market.OpenMarket(market.tradingDate, market.startTime, market.endTime);

            _context.MarketSessions.Add(marketSession);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Suspended(int marketId, DateOnly day)
        {
            var market = await GetAsync(marketId);

            if (market is null)
            {
                return false;
            }

            market.Suspended(day);

            return true;

        }

        public async Task OpenMarketAsync()
        {
            var Today = DateOnly.FromDateTime(DateTime.Now);

            var Schedule = Get(Today);

            if (Schedule is null)
                return;

            if (Schedule.IsHoliday)
            {
                return;
            }

            var Markets = _context.Markets
                .Include(x => x.MarketSessions)
                .FirstOrDefault(x => x.IsActive);

            if (Markets is null)
            {
                return;
            }

            
            await _context.SaveChangesAsync();

            await _marketJobScheduler.SchedulePricesJobAsync(Markets.Id);

        }

        
        
        
    }
}