using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Orders
{
    /// <summary>
    /// سفارش های ثبت شده برای هر سهم
    /// </summary>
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
        protected Order()
        {
            
        }
        public Order(Guid InvestorId,int symbolId,OrderStatus orderStatus , OrderSide orderSide , decimal quantity , decimal filledQuantity , decimal price)
        {
            Id = Guid.NewGuid();
            SymbolId = symbolId;
            Status = orderStatus;
            Side = orderSide;
            Quantity = quantity;
            FilledQuantity = filledQuantity;
            Price = price;  
            CreatedAt = DateTime.Now;   
        }
    }
}
