using BrokeragePlatform.Application.Contract;
using BrokeragePlatform.Domain.Entities.Watchlist;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Interfaces.WatchLists
{
    public interface IWatchListService : ICustomService<WatchList,int>
    {
        public Task<int> AddSymbolToWatchList(int watchListId, int symbolId);
        public Task<bool> RemoveSymbolFromWatchList(int watchListId, int symbolId);
    }
}
