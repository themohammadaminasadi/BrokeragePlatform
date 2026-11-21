using BrokeragePlatform.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Exception.Market
{
    public class SymbolDomainException : DomainException
    {
        public SymbolDomainException(string message) : base(message)
        {

        }
    }
}
