using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.ValueObjects
{
    public sealed record OrderPrice
    {
        public long Value { get;}

        private OrderPrice(long value) => Value = value;

        public static OrderPrice Create(long value)
        {
            if (value <= 0) 
                throw new ArgumentOutOfRangeException("value");
            
            return new OrderPrice(value);
        }
            
    }
}
