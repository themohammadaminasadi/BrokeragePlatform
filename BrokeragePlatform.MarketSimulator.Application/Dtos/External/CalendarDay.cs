using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.External
{
    public class CalendarDay
    {
        private static readonly CultureInfo Persian = CultureInfo.GetCultureInfo("fa-IR");

        [JsonPropertyName("date")]
        public required DateOnly Date { get; init; }

        [JsonPropertyName("shamsiDate")]
        public required string ShamsiDate { get; init; }

        [JsonPropertyName("isHoliday")]
        public required bool IsHoliday { get; init; }

        [JsonPropertyName("holidayDescription")]
        public string? HolidayDescription { get; init; }

        [JsonPropertyName("dayName")]
        public string DayName => Persian.DateTimeFormat.GetDayName(Date.DayOfWeek);
    }
}
