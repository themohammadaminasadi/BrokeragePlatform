using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Market
{
    public class SymbolDetails
    {
        public int SymbolDetailId { get; set; }
        public long FromPrice { get; set; }
        public long ToPrice { get; set; }

        //public bool IsActive { get; set; } ??

        public Symbol Symbol { get; set; }
    }
}
