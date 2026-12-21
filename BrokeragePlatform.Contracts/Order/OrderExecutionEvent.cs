using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Contracts.Order
{
    public class OrderExecutionEvent 
    {
        public Guid ExecutionId { get; set; }

        public Guid OrderId { get; set; }

        public long ExecutedQuantity { get; set; }

        public long ExecutionPrice { get; set; }

        public DateTime ExecutedAt { get; set; }
    }
}
