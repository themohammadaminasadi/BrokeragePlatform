using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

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

        public Task<string> GetYearCalenderAsync(int year)
        {
            var Url = $"https://api.persian-calendar.ir/api/v1/calendar/get-year/{year}";

            var Response = _httpClient.GetStringAsync(Url) ;

            _logger.LogInformation($"{Response}");

            return Response;
        }
    }
}
