//using BrokeragePlatform.Domain.Entities.Orders;
using BrokeragePlatform.SharedDomain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Trading
{
    /// <summary>
    /// معامل انجام شده از طریق اجرای سفارش
    /// </summary>
    public class Trade : IEntity, IUpdatableEntity
    {
        public Guid Id { get;private set; }

        public Guid OrderId { get;private set; }
        public Guid InvestorId { get;private set; }

        //public Order Order { get; set; }

        //Refactor And Use Value Object In Quantity , Price 
        public long Quantity { get; private set; }
        public long Price { get; private set; }

        /// <summary>
        /// مبلغ کل معامله
        /// </summary>
        public decimal TotalAmount { get; private set; }
        
        /// <summary>
        /// زمان اجرای معامله
        /// </summary>
        public DateTime ExecutedAt { get; private set; }
        public DateTime? UpdatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Guid UpdatedByUserId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public DateTime CreatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        private Trade(Guid orderId,Guid investorId,long quantity,long price)
        {
            OrderId = orderId;
            InvestorId = investorId;
            Price = price;
            Quantity = quantity;
        }
        public static Trade Create(Guid orderId, Guid investorId, long quantity, long price)
        {
            var Trade =  new Trade(orderId, investorId, quantity, price);
            return Trade;
        }

    }
}
