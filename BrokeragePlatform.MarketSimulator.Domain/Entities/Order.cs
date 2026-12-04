using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    /// <summary>
    /// اطلاعات سفارش، قیمت، تعداد، زمان، سمت خرید یا فروش و وضعیت
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public int SymbolId { get; set; }
        public int MarketId { get; set; }
        public long Price { get; set; }
        public long Quantity { get; set; }
        public string NationalCode { get; set; }
        public int TradingAccountId { get; set; }
        public OrderSide Side { get; set; }
        public long FilledQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public long RemainingQuantity => Quantity - FilledQuantity;

        public static Order Create(
    int symbolId,
    int marketId,
    long price,
    long quantity,
    int tradingAccountId,
    OrderSide side)
        {
            if (symbolId <= 0)
                throw new ArgumentException("Invalid symbol ID.");

            if (marketId <= 0)
                throw new ArgumentException("Invalid market ID.");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            return new Order
            {
                SymbolId = symbolId,
                MarketId = marketId,
                Price = price,
                Quantity = quantity,
                TradingAccountId = tradingAccountId,
                Side = side,
                FilledQuantity = 0,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Open
            };
        }


        public void UpdateFilledQuantity(long quantity)
        {
            if (quantity <= 0)
            {
                throw new System.Exception("");
            }

            if (quantity > FilledQuantity)
            {
                throw new System.Exception("");
            }


            FilledQuantity += quantity;

            Status = RemainingQuantity == 0
            ? OrderStatus.Filled
            : OrderStatus.PartiallyFilled;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Cancelled || Status == OrderStatus.Filled)
            {
                throw new System.Exception("");
            }

            Status = OrderStatus.Cancelled; 
        }
    }
}
