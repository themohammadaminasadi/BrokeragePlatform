using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    public class MarketTradingSchedule
    {
        public int Id { get; set; }

        public DateOnly Date { get; set; }

        public string ShamsiDate { get; set; }

        public string DayName { get; set; }

        public bool IsHoliday { get; set; }

        public string? HolidayDescription { get; set; }
    }
}
