using BrokeragePlatform.MarketSimulator.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Exception.Market
{
    public class SymbolDomainException : DomainException
    {
        public SymbolDomainException(string message) : base(message)
        {

        }
    }
}
