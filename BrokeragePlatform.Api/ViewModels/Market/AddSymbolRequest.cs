using BrokeragePlatform.Domain.Enums.Symbol;

namespace BrokeragePlatform.Api.ViewModels.Market
{
    public class AddSymbolRequest
    {
        public string Name { get; set; }
        public int MarketSimulatorSymbolId { get; set; }
        public long lastPrice { get; set; }
        public string CompanyName { get; set; }
        
        public string Code { get; set; }
        public int MarketId { get; set; }
        public decimal fromPrice { get; set; }
        public decimal toPrice { get; set; }
        public SymbolStatus SymbolStatus { get; set; }

    }
}
