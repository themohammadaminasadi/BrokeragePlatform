using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.ValueObjects
{
    public readonly record struct OrderNumber
    {
        public string Value { get; }

        private OrderNumber(string value) => Value = value;

        public static OrderNumber Create() 
            { return new OrderNumber($"ODR-{Guid.NewGuid()}"); }
        
        public override string ToString() => Value;

        public static implicit operator string(OrderNumber email) => email.Value;

        public static OrderNumber CreateFromValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("شماره سفارش معتبر نیست");

            return new OrderNumber(value);
        }


    }
}
