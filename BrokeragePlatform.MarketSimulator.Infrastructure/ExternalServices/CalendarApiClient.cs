using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.ExternalServices
{
    public class CalendarApiClient : ICalendarApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CalendarApiClient> _logger;

        public CalendarApiClient(HttpClient httpClient,ILogger<CalendarApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<CalendarYearResponse> GetYearCalenderAsync(int year)
        {
            var url = $"https://api.persian-calendar.ir/api/v1/calendar/get-year/{year}";

            var json = await _httpClient.GetStringAsync(url);
            var calendarResponse = JsonSerializer.Deserialize<CalendarYearResponse>(json);

            if (calendarResponse?.Data is null)
                throw new JsonException("پاسخ سرویس تقویم آرایهٔ data ندارد.");

            _logger.LogInformation(
                "تقویم سال {Year} با {DayCount} روز دریافت شد.",
                year,
                calendarResponse.Data.Count);

            return calendarResponse;
        }
    }
}
