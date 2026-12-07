using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    /// <summary>
    /// نمایانگر اطلاعات مربوط به هر مرحله از اجرای یک سفارش معاملاتی است.
    /// این کلاس جزئیاتی مانند تعداد سهام معامله‌شده، قیمت واقعی اجرا و زمان انجام معامله را نگهداری می‌کند.
    /// </summary>
    public class OrderExecution
    {
        public Guid Id { get; private set; }

        public decimal Quantity { get; private set; }
        public decimal Price { get; private set; }

        public DateTime ExecutionAt { get; }

        public Order? Order { get; set; }
    }
}
