using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    public class OrderHistory
    {
        internal OrderHistory(Guid orderId, OrderStatus previousStatus
            , OrderStatus newStatus, string? description)
        {
            Id = Guid.NewGuid();
            OrderId = orderId;
            PreviousStatus = previousStatus;
            NewStatus = newStatus;
            CreatedAt = DateTime.Now;
            Description = description;
        }

        public Guid Id { get; private set; }

        public Guid OrderId { get; private set; }

        public OrderStatus PreviousStatus { get; private set; }

        public OrderStatus NewStatus { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public string? Description { get; private set; }
    }
}
