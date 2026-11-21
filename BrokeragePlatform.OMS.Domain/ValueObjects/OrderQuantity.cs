using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.ValueObjects
{
    public sealed record OrderQuantity
    {
        public long Value { get; }

        private OrderQuantity(long value) => Value = value;

        public static OrderQuantity Create(long value)
        {
            if (value <= 0) 
                throw new ArgumentOutOfRangeException("تعداد سهم نمیتواند منفی باشد");


            return new OrderQuantity(value); 
        }




    }
}
