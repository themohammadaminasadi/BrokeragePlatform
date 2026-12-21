using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Contracts.Order
{
    public class OrderExecutionEvent 
    {
        /// <summary>
        /// شناسه ترید در msk
        /// </summary>
        public Guid ExecutionId { get; set; }

        /// <summary>
        /// شناسه سفارشی که از سمت oms ارسال شده است
        /// </summary>
        public Guid OrderId { get; set; }
        /// <summary>
        /// تعداد سهم هایی که معامله شده اند 
        /// </summary>

        public long ExecutedQuantity { get; set; }

        /// <summary>
        /// با چه قیمتی معامله انجام شده است؟
        /// </summary>
        public long ExecutionPrice { get; set; }

        /// <summary>
        /// در چه تاریخی معامله انجام شده است 
        /// </summary>
        public DateTime ExecutedAt { get; set; }
    }
}
