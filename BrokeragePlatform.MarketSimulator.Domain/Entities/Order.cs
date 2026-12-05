using BrokeragePlatform.MarketSimulator.Domain.Shared.Exceptions;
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
        public int Id { get;private set; }
        public int SymbolId { get; private set; }
        public int MarketId { get; private set; }
        public long Price { get; private set; }
        public long Quantity { get; private set; }
        public string NationalCode { get; private set; }
        public int TradingAccountId { get; private set; }
        public OrderSide Side { get; private set; }
        public long FilledQuantity { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public long RemainingQuantity => Quantity - FilledQuantity;

        public static Order Create(int symbolId,int marketId,long price,long quantity,int tradingAccountId,OrderSide side)
        {
            if (symbolId <= 0)
                throw new ArgumentException("شناسه ی نماد وجود ندارد.");

            if (marketId <= 0)
                throw new ArgumentException("شناسه ی بازار وجود ندارد");

            if (price <= 0)
                throw new ArgumentException("قیمت باید بزرگتر از صفر باشد.");

            if (quantity <= 0)
                throw new ArgumentException("مقدار باید بزرگتر از صفر باشد.");

            if(tradingAccountId <= 0)
                throw new ArgumentException("شناسه ی حساب معاملاتی وجود ندارد.");

            if(side != OrderSide.Buy && side != OrderSide.Sell)
                throw new ArgumentException("وضعیت سفارش نامعتبر است."); 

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

            if (quantity > RemainingQuantity)
            {
                throw new System.Exception("");
            }

            if (Status == OrderStatus.Filled || Status == OrderStatus.Cancelled)
                throw new System.Exception("");


            FilledQuantity += quantity;

            var NewStatus = RemainingQuantity == 0
            ? OrderStatus.Filled
            : OrderStatus.PartiallyFilled;

            if (Status  != NewStatus)
            {
                ChangeStatus(NewStatus);
            }
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Cancelled || Status == OrderStatus.Filled)
            {
                throw new System.Exception("");
            }

            Status = OrderStatus.Cancelled; 
        }


        private bool CanTransactionTo(OrderStatus newStatus)
        {
            return Status switch
            {
                OrderStatus.Open =>
                    newStatus is OrderStatus.Cancelled
                        or OrderStatus.PartiallyFilled
                        or OrderStatus.Cancelled,

                OrderStatus.PartiallyFilled =>
                    newStatus is OrderStatus.Filled,
                     

                OrderStatus.Filled => false,
                OrderStatus.Cancelled => false,
                

                _ => false

            };
        }

        public void ChangeStatus(OrderStatus newStatus, string? description = null)
        {
            if (Status == newStatus)
            {
                throw new System.Exception("وضعیت جدید با وضعیت قدیم یکی هست");
            }

            if (!CanTransactionTo(newStatus))
                throw new DomainException(
                    $"نمیتوان وضعیت قدیم را به وضعیت جدید {Status} to {newStatus}");


            Status = newStatus;
        }

    }
}
