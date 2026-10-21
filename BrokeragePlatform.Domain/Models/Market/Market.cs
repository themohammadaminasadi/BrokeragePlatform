using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Market
{
    public class Market
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
