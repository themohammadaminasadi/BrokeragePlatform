using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Contract
{
    public interface ICustomService<T , TKey>  where T : class
    {
        Task<TKey> Add(T item);
        Task<T?> GetAsync(TKey id);
        Task<List<T>> GetAllAsync();
        Task<bool> Delete(TKey id);
    }
}
