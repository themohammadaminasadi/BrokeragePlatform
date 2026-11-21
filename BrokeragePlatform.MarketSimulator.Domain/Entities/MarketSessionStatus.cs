using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    public enum MarketSessionStatus
    {
        Scheduled = 1,
        Open = 2,
        Suspended = 3,
        Closed = 4,
        Cancelled = 5
    }
}
