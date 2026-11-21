using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Shared.Exceptions
{
    public class DomainException : System.Exception
    {
        public DomainException(string message):base(message)
        {
            
        }
    }
}
