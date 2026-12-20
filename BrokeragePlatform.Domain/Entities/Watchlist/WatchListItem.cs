using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.SharedDomain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Watchlist
{
    /// <summary>
    /// موارد داخل هر فهرست مورد علاقه از نماد های بورسی
    /// </summary>
    public class WatchListItem : IEntity , IDeletableEntity
    {
        public int Id { get; private set; }
        public int WatchListId { get; private set; }

        public WatchList WatchList { get; set; }
        public int SymbolId { get; private set; }

        public Symbol Symbol { get; set; }
        public DateTime? DeletedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool? IsDelete { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public DateTime CreatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        protected WatchListItem()
        {
            
        }

        internal WatchListItem(int watchListId , int symbolId)
        {
            WatchListId = watchListId;
            SymbolId = symbolId;
        }

        internal static WatchListItem AddSymbolToWatchList(int symbolId,int watchListId)
        {
            var Item = new WatchListItem(symbolId, watchListId);
            return Item;
        }

    }
}
