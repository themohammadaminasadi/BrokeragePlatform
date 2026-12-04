using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    public enum OrderStatus
    {
        Open = 1,
        PartiallyFilled = 2,
        Filled = 3,
        Cancelled = 4
    }
}
