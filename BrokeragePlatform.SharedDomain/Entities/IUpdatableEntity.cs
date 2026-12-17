using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.SharedDomain.Entities
{
    public interface IUpdatableEntity
    {
        public DateTime? UpdatedAt { get; set; }
        public Guid UpdatedByUserId { get; set; }
    }
}
