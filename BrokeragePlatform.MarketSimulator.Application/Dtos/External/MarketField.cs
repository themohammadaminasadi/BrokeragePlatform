using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.External
{
    public class MarketField<T> where T : struct
    {
        [JsonPropertyName("value")]
        public T? Value { get; init; }

        [JsonPropertyName("state")]
        public int? State { get; init; }
    }
}
