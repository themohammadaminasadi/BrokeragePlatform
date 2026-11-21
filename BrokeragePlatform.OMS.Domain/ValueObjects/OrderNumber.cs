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


    }
}
