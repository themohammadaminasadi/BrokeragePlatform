using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Domain.Entities.Portfolio;
using BrokeragePlatform.SharedDomain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Watchlist
{
    /// <summary>
    /// فهرست نمادهای موردعلاقه مثلاً چه کسی این فهرست را ساخته است ؟ نام آن چیست ؟ و چه زمانی ایجاد شده است ؟ یا اسم فهرست مورد علاقه
    /// </summary>
    public class WatchList : IEntity, IUpdatableEntity, IDeletableEntity
    {
        public int Id { get;private set; }

        public string Name { get; private set; }


        public Guid InvestorId { get; private set; }

        public Investor Investor { get; private set; }
        public DateTime? UpdatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Guid UpdatedByUserId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public DateTime? DeletedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool? IsDelete { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }



        private readonly List<WatchListItem> _items = new();

        public IReadOnlyCollection<WatchListItem> Items => _items.AsReadOnly();

        public DateTime CreatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        protected WatchList()
        {
            
        }

        private WatchList(string name,Guid investorId)
        {
            Name = name;
            InvestorId = investorId;
            CreatedAt = DateTime.Now;
        }

        public static WatchList Create(string name,Guid investorId) 
        {
            var watchlist = new WatchList(name,investorId);
            return watchlist;
        }

        

        public WatchListItem AddSymbolToList(int symbolId)
        {
            if (Id == 0)
                throw new InvalidOperationException("ابتدا واچ‌لیست را ذخیره کنید.");

            var item = WatchListItem.AddSymbolToWatchList(symbolId, Id);
            _items.Add(item);
            return item;
        }

        public void RemoveSymbolFromList(int symbolId)
        {
            var item = _items.FirstOrDefault(x => x.SymbolId == symbolId);
            if (item != null)
            {
                _items.Remove(item);
            }
        }



    }
}
