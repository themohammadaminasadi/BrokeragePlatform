using BrokeragePlatform.Application.Contract;
using BrokeragePlatform.Domain.Entities.Market;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Interfaces
{
    public interface IMarketService : ICustomService<Market,int>
    {
        Task<int> Add(Market item);
        Task<Market?> GetAsync(int id);
        Task<List<Market>> GetAllAsync();
        Task<bool> Delete(int id);
    }
}
