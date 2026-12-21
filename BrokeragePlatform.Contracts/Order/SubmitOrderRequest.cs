using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Contracts.Order
{
    public class SubmitOrderRequest
    {
        public Guid OrderId { get; set; }

        public Guid InvestorId { get; set; }

        public Guid TradingAccountId { get; set; }

        public Guid SymbolId { get; set; }

        public Guid MarketId { get; set; }

        public OrderSide Side { get; set; }

        public OrderStatus Type { get; set; }

        public long Quantity { get; set; }

        public long? Price { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
