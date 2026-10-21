using BrokeragePlatform.Domain.Models.Investors;
using BrokeragePlatform.Domain.Models.Market;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Orders
{
    public class Order
    {
        public Guid Id { get; set; }

        public Guid InvestorId { get; set; }

        public Investor  Investor { get; set; }

        public int SymbolId { get; set; }

        public Symbol Symbol { get; set; }

        public OrderSide Side { get; set; }

        public OrderStatus Status { get; set; }

        public decimal Quantity { get; set; }

        /// <summary>
        /// تعداد سهم هایی که تا این لحظه از سفارش معامله شده اند
        /// </summary>
        public decimal FilledQuantity { get; set; }

        public decimal Price { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
