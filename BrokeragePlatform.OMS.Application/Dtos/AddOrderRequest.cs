using BrokeragePlatform.OMS.Domain.Entities.Orders;

namespace BrokeragePlatform.OMS.Application.Dtos
{
    public class AddOrderRequest
    {
        public Guid InvestorId { get; set; }
        public int SymbolId { get; set; }
        public Guid TradingAccountId { get; set; }
        public OrderSide Side { get; set; }
        public TimeInForce TimeInForce { get; set; }
        public OrderType Type { get; set; }
        public long Quantity { get; set; }

        public long Price { get; set; }

    }
}

