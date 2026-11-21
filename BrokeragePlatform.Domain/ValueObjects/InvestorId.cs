using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.ValueObjects
{
    ///This Object is Immutablility Because After Build , This is not Immutab. 
    /// <summary>
    /// 
    /// </summary>
    public readonly record struct InvestorId
    {
        public Guid Value { get; }
        
        private InvestorId(Guid value) => Value = value;    

        public static InvestorId From(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("شناسه سرمایه گذار نمیتوانند خالی باشد", nameof(value));
            }

            return new InvestorId(value);
        }

        public override string ToString() => Value.ToString();

    }
}
