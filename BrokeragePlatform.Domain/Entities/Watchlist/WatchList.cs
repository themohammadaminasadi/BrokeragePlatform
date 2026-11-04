using BrokeragePlatform.Domain.Entities.Investors;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Watchlist
{
    /// <summary>
    /// فهرست نمادهای موردعلاقه مثلاً چه کسی این فهرست را ساخته است ؟ نام آن چیست ؟ و چه زمانی ایجاد شده است ؟ یا اسم فهرست مورد علاقه
    /// </summary>
    public class WatchList
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime CreatedAt { get; set; }

        public Guid InvestorId { get; set; }

        public Investor Investor { get; set; }
    }
}
