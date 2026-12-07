using BrokeragePlatform.Domain.Enums.Symbol;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Dtos.Symbols
{
    public class CreateSymbol
    {
        public string Name { get; private set; }
        public int MarketSimulatorSymbolId { get; private set; }
        public string CompanyName { get; private set; }
        public long lastPrice { get; private set; }

        public string Code { get; private set; }

        public SymbolStatus SymbolStatus { get; set; }

        public int MarketId { get; private set; }
        public decimal FromPrice { get; set; }
        public decimal ToPrice { get; set; }
    }
}
