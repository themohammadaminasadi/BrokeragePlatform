using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Contracts.MarketData
{
    public class SymbolDto
    {
        public int Id { get;  set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public long LastPrice { get; set; }
        public int MarketId { get; set; }
        public string MarketCode { get; set; }
        public string SymbolCompanyName { get; set; }
        public string Status { get; set; }
        public DateTime CreatAt { get;  set; }
        public string MarketName { get; set; }

        public List<SymbolDetailsDto> Details { get; set; }

    }
}
