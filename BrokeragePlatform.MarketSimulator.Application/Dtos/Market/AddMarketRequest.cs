using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.Market
{
    public class AddMarketRequest
    {
        public string Code { get;  set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }
    }
}
