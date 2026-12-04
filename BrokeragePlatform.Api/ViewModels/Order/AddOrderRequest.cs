using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
//using BrokeragePlatform.Domain.Entities.Orders;

namespace BrokeragePlatform.Api.ViewModels.Order
{
    public class AddOrderRequest
    {
        public Guid InvestorId { get; set; }
        public int SymbolId { get; set; }
        //public OrderSide Side { get; set; }
        //public OrderStatus Status { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
