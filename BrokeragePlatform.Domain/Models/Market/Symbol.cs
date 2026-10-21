using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Market
{
    /// <summary>
    /// مشخصات نماد
    /// </summary>
    public class Symbol
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public int MarketId { get; set; }
        public Market Market { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatAt { get; set; }
    }
}
