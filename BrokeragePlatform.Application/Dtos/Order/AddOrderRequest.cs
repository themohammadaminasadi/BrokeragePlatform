using BrokeragePlatform.Domain.Entities.Market;
//using BrokeragePlatform.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Dtos.Order;

public class AddOrderRequest
{
    
    public Guid InvestorId { get; set; }
    public int SymbolId { get; set; }
    //public OrderSide Side { get; set; }
    //public OrderStatus Status { get; set; }
    public decimal Quantity { get; set; }

    public decimal Price { get; set; }
    
}
