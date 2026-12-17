using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.SharedDomain.Entities
{
    public interface IDeletableEntity
    {
        public DateTime? DeletedAt { get; set; }
        public bool? IsDelete { get; set; }
    }
}
