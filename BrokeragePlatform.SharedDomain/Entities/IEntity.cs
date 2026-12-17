using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.SharedDomain.Entities
{
    public interface IEntity
    {
        public DateTime CreatedAt { get; set; }
    }
}
