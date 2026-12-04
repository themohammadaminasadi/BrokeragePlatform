using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    public class SymbolDetails
    {
        [Key]
        public int SymbolDetailId { get; private set; }

        public long FromPrice { get; private set; }

        public long ToPrice { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? ExpiredAt { get; private set; }

        public bool IsActive { get; private set; }

        public int SymbolId { get; private set; }

        public Symbol Symbol { get; private set; }

        internal SymbolDetails(long fromPrice , long toPrice,bool isActive,
            int symbolId) 
        {
            FromPrice = fromPrice;
            ToPrice = toPrice;
            IsActive = isActive;
            CreatedAt = DateTime.Now;
            SymbolId = symbolId;
        }
    }
}
