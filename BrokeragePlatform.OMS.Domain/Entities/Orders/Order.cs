using BrokeragePlatform.OMS.Domain.Entities;
using BrokeragePlatform.OMS.Domain.Shared.Exceptions;
using BrokeragePlatform.OMS.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    /// <summary>
    /// سفارش های ثبت شده برای هر سهم
    /// </summary>
    public class Order 
    {
        public Guid Id { get;private set; }
        public Guid InvestorId { get; private set; }
        public Guid TradingAccountId { get; private set; }
        public OrderNumber OrderNumber { get; private set; }
        public int SymbolId { get; private set; }
        
        /// <summary>
        /// خرید یا فروش
        /// </summary>
        public OrderSide Side { get; private set; }
        public OrderStatus Status { get; private set; }
        public OrderQuantity Quantity { get; private set; }

        /// <summary>
        /// تعداد سهم هایی که تا این لحظه از سفارش معامله شده اند
        /// </summary>
        public long FilledQuantity { get; private set; }

        /// <summary>
        /// تعداد سهم هایی که لغو شده اند در معامله
        /// </summary>
        public long CancelledQuantity { get; private set; }

        public long RemainingQuantity => Quantity.Value - FilledQuantity - CancelledQuantity;
        public OrderPrice? Price { get; private set; }
        public TimeInForce TimeInForce { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        // بهترین قیمت سیستم یا قیمت را خود سرمایه گذار انتخاب کرده است ؟ 
        public OrderType OrderType { get; private set; }
        /// <summary>
        /// دلیل رد شدن سفارش
        /// </summary>
        public string? RejectionReason { get; private set; }
        public List<OrderExecution?> OrderExecutions { get; private set; } = new List<OrderExecution?>();
        private readonly List<OrderHistory> _histories = new();
        public IReadOnlyCollection<OrderHistory> Histories =>
            _histories.AsReadOnly();
        protected Order()
        {
            
        }
        /// <summary>
        /// Create Order
        /// </summary>
        /// <param name="InvestorId"></param>
        /// <param name="tradingAccountId"></param>
        /// <param name="symbolId"></param>
        /// <param name="orderStatus"></param>
        /// <param name="orderSide"></param>
        /// <param name="quantity"></param>
        /// <param name="filledQuantity"></param>
        /// <param name="price"></param>
        /// <param name="orderType"></param>
        /// <param name="timeInForce"></param>
        public Order(Guid InvestorId, Guid tradingAccountId, int symbolId,OrderStatus orderStatus 
            , OrderSide orderSide , OrderQuantity quantity , long filledQuantity
            , long price , OrderType orderType , TimeInForce timeInForce)
        {
            Id = Guid.NewGuid();
            TradingAccountId = tradingAccountId;
            OrderNumber = OrderNumber.Create();
            SymbolId = symbolId;
            Status = orderStatus;
            Side = orderSide;
            Quantity = quantity;
            FilledQuantity = filledQuantity;
            Price = OrderPrice.Create(price);  
            CreatedAt = DateTime.UtcNow;
            OrderType = orderType;
            TimeInForce = timeInForce;

            new OrderHistory(Id, orderStatus, OrderStatus.None, null);
        }

        public static Order Create(
    Guid investorId,
    Guid tradingAccountId,
    int symbolId,
    OrderSide side,
    OrderQuantity quantity,
    long? price,
    OrderType orderType,
    TimeInForce timeInForce)
        {
            if (orderType == OrderType.Limit && price is null)
            {
                throw new DomainException("زمانی که سفارش را از نوع limit مشخص میکنید باید قیمت را وارد کنید");
            }

            if (orderType == OrderType.Market && price is not null)
            {
                throw new DomainException("در نوع سفارش Market نمیتوانید قیمت وارد کنید");
            }

            var order = new Order();

            order.Id = Guid.NewGuid();

            order.InvestorId = investorId;
            order.TradingAccountId = tradingAccountId;
            order.SymbolId = symbolId;

            order.OrderNumber = OrderNumber.Create();

            order.Side = side;
            order.Quantity = quantity;
            order.FilledQuantity = 0;

            order.Price = price.HasValue ? OrderPrice.Create(price.Value) : null;
            order.OrderType = orderType;
            order.TimeInForce = timeInForce;

            order.Status = OrderStatus.Pending;

            order.CreatedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            order._histories.Add(
                new OrderHistory(
                    order.Id,
                    OrderStatus.None,
                    OrderStatus.Pending,
                    "Order created"));

            return order;
        }

        //public Order(Guid InvestorId, Guid tradingAccountId, int symbolId, OrderStatus orderStatus
        //    , OrderSide orderSide, decimal quantity, decimal filledQuantity
        //    , decimal price, OrderType orderType, TimeInForce timeInForce)
        //{
        //    Id = Guid.NewGuid();
        //    TradingAccountId = tradingAccountId;
        //    OrderNumber = OrderNumber.Create();
        //    SymbolId = symbolId;
        //    Status = orderStatus;
        //    Side = orderSide;
        //    Quantity = quantity;
        //    FilledQuantity = filledQuantity;
        //    Price = price;
        //    CreatedAt = DateTime.Now;
        //    OrderType = orderType;
        //    TimeInForce = timeInForce;

        //    new OrderHistory(Id, orderStatus, OrderStatus.None, null);
        //}


        private bool CanTransactionTo(OrderStatus newStatus)
        {
            return Status switch
            {
                OrderStatus.Pending =>
                    newStatus is OrderStatus.SendingMatchine
                    or OrderStatus.Rejected,

                OrderStatus.SendingMatchine => 
                    newStatus is OrderStatus.Open 
                        or OrderStatus.Rejected,

                OrderStatus.Open => 
                    newStatus is OrderStatus.Cancllled 
                        or OrderStatus.PartiallyFilled
                        or OrderStatus.Cancllled,

                OrderStatus.PartiallyFilled => 
                    newStatus is OrderStatus.Filled
                     or OrderStatus.PartiallyCancelled,

                OrderStatus.Filled => false,
                OrderStatus.Cancllled => false,
                OrderStatus.PartiallyCancelled => false,
                OrderStatus.Rejected => false,

                OrderStatus.None => false,

               _ => false

            };
        }

        public void ChangeStatus(OrderStatus newStatus,string? description = null)
        {
            if (Status == newStatus)
            {
                throw new Exception("وضعیت جدید با وضعیت قدیم یکی هست");
            }

            if (!CanTransactionTo(newStatus))
                throw new DomainException(
                    $"Cannot change order status from {Status} to {newStatus}");

            var PrevisuStatus = Status;

            Status = newStatus;

            var HistoryOrder =   new OrderHistory(Id,PrevisuStatus, newStatus, description);

            _histories.Add(HistoryOrder);

            UpdatedAt = DateTime.Now;
        }

        public void StartSending()
        {
            ChangeStatus(OrderStatus.SendingMatchine);
        }

        public void Open()
        {
            ChangeStatus(OrderStatus.Open);
        }

        public void Reject(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new DomainException("reason can not empty");
            }
            ChangeStatus(OrderStatus.Rejected);
        }

        public void Cancel()
        {
            

            var Remaining = RemainingQuantity;

            if (Remaining <= 0 )
            {
                throw new DomainException("سهمی برای کنسل کردن وجود ندارد");
            }

            var NewStatus = FilledQuantity > 0 ? OrderStatus.PartiallyCancelled
                : OrderStatus.Cancllled;

            if (!CanTransactionTo(NewStatus))
            {
                throw new DomainException($"سفارش را نمیتوان از وضعیت {Status} به {NewStatus}");
            }

            // تعداد سهم هایی که میخواهد لغو شوند به سهم هایی که قبلاً لغو شده است اضافه بکن
            CancelledQuantity += Remaining;

            ChangeStatus(NewStatus, "Remaining order quantity cancelled.");

        }



        public Order(Guid InvestorId, int symbolId, OrderSide orderSide
            , OrderQuantity quantity, long price)
        {
            Id = Guid.NewGuid();
            SymbolId = symbolId;
            Status = OrderStatus.Open;
            Side = orderSide;
            Quantity = quantity;
            FilledQuantity = 0;
            Price = OrderPrice.Create(price);
            CreatedAt = DateTime.Now;
        }
    }
}
