using BrokeragePlatform.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Exception.Portfolio
{
    public class PortfolioDomainException : DomainException
    {
        public PortfolioDomainException(string message) : base(message)
        {
        }
    }
}
