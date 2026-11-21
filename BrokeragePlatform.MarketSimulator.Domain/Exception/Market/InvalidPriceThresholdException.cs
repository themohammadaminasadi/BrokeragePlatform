using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Exception.Market
{
    public class InvalidPriceThresholdException : SymbolDomainException
    {
        public InvalidPriceThresholdException(string message) : base(message)
        {

        }
    }
}
