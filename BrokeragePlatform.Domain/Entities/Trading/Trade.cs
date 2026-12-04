//using BrokeragePlatform.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Trading
{
    /// <summary>
    /// معامل انجام شده از طریق اجرای سفارش
    /// </summary>
    public class Trade
    {
        public Guid Id { get; set; }

        public Guid OrderId { get; set; }

        //public Order Order { get; set; }

        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        /// <summary>
        /// مبلغ کل معامله
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// زمان اجرای ماعمله
        /// </summary>
        public DateTime ExecutedAt { get; set; }
    }
}
