using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.Market
{
    public class OpenMarketRequest
    {
        public DateOnly tradingDate { get; set; }

        public TimeOnly startTime { get; set; }

        public TimeOnly endTime { get; set; }
    }
}
