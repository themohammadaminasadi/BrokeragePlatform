using BrokeragePlatform.Application.Dtos.Investor;
using BrokeragePlatform.Domain.Entities.Investors;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Contract
{
    public interface ICustomService<T , TKey>  where T : class
    {
        Task<TKey> Add(T item);
        Task<T?> GetAsync(TKey id);
        Task<List<T>> GetAllAsync();
        Task<bool> Delete(TKey id);
    }
}
