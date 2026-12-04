using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Services
{
    public class CalanderDayService : ICalanderDayService
    {
        private readonly AppllicationDbContext _context;
        

        public CalanderDayService(AppllicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Add(List<CalendarDay> dtos)
        {
            foreach (var dto in dtos)
            {
                var marketTradingSchedule = new MarketTradingSchedule
                {
                    Date = dto.Date,
                    ShamsiDate = dto.ShamsiDate,
                    DayName = dto.DayName,
                    IsHoliday = dto.IsHoliday,
                    HolidayDescription = dto.HolidayDescription
                };

                _context.MarketTradingSchedules.Add(marketTradingSchedule);
            }

            var result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}
