using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Exception.Market
{
    public class InvalidPriceThresholdException : SymbolDomainException
    {
        public InvalidPriceThresholdException(string message) : base(message)
        {

        }
    }
}
