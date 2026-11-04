using BrokeragePlatform.Domain.Entities.Market;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Watchlist
{
    /// <summary>
    /// موارد داخل هر فهرست مورد علاقه از نماد های بورسی
    /// </summary>
    public class WatchListItem
    {
        public int Id { get; set; }
        public int WatchListId { get; set; }

        public WatchList WatchList { get; set; }
        public int SymbolId { get; set; }

        public Symbol Symbol { get; set; }

        public DateTime AddedAt { get; set; }




    }
}
