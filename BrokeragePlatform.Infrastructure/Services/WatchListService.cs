using BrokeragePlatform.Application.Interfaces.WatchLists;
using BrokeragePlatform.Domain.Entities.Watchlist;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Services
{
    public class WatchListService : IWatchListService
    {
        private readonly AppllicationDbContext _context;

        public WatchListService(AppllicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Add(WatchList item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                return 0;
            }

            _context.WatchLists.Add(item);

            var Result = await _context.SaveChangesAsync();

            return Result;
        }

        public async Task<int> AddSymbolToWatchList(int watchListId, int symbolId)
        {
            var watchList = await GetAsync(watchListId);

            watchList.AddSymbolToList(symbolId);
            await _context.SaveChangesAsync();
            return watchList.Id;
        }

        public async Task<bool> Delete(int id)
        {
            var WatchList = await _context
                .WatchLists.FirstOrDefaultAsync(x=>x.Id == id);

            _context.WatchLists.Remove(WatchList);

            var Result = await _context.SaveChangesAsync();

            return Result > 0;
        }

        public async Task<List<WatchList>> GetAllAsync()
        {
            return await _context.WatchLists.AsNoTracking().ToListAsync();
        }

        public async Task<WatchList?> GetAsync(int id)
        {
            return await _context.WatchLists.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> RemoveSymbolFromWatchList(int watchListId, int symbolId)
        {
            var watchList = await GetAsync(watchListId);
            if (watchList == null)
                return false;

            watchList.RemoveSymbolFromList(symbolId);
            var Result = await _context.SaveChangesAsync();
            return Result > 0;
        }
    }
}
