using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Exception.Portfolio
{
    public class InvalidQuantityBuyAssetException : PortfolioDomainException
    {
        public InvalidQuantityBuyAssetException(string message) : base(message)
        {
        }
    }
}
