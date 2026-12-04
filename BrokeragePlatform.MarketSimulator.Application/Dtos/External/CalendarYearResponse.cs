using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.External
{
    public class CalendarYearResponse
    {
        [JsonPropertyName("data")]
        public required List<CalendarDay> Data { get; init; }
    }
}
