using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    public class SymbolDetails
    {
        public int SymbolDetailId { get; set; }
        public decimal FromPrice { get; set; }
        public decimal ToPrice { get; set; }

        //public bool IsActive { get; set; } ??

        public Symbol Symbol { get; set; }
    }
}
