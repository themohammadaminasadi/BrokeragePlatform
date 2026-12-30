using BrokeragePlatform.SharedApplication.Wrappers;
using BrokeragePlatform.SharedDomain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Contract
{
    public interface IAppDbContext : IDisposable,IAsyncDisposable
    {
        Task<Result> TrySaveChangesAsync(CancellationToken ct = default);

        Task SaveChangesAsync(CancellationToken ct = default);

        //DbSet<TEntity> Set<TEntity>() where TEntity : class, IEntity;

        //IQueryable<TSpResult> Sp<TSpResult,TSpParameter>(TSpParameter parameter)
        //    where TSpResult : class, ISpResult<TSpParameter>;
    }
}
