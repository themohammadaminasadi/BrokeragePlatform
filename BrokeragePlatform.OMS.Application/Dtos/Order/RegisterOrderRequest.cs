using BrokeragePlatform.OMS.Domain.Entities.Orders;

namespace BrokeragePlatform.OMS.Application.dto.orders  
{
    public class RegisterOrderRequest
    {
        public Guid InvestorId { get; set; }
        public Guid TradingAccountId { get; set; }

        public string SymbolCode { get; set; }

        public OrderSide Side { get; set; }

        public OrderType Type { get; set; }

        public TimeInForce? TimeInForce { get; set; }
        public long? Price { get; set; }

        public long Quantity { get; set; }


    }
}
