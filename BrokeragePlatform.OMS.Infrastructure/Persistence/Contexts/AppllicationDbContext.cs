

using BrokeragePlatform.OMS.Application.Contract;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.OMS.Infrastructure.Persitence.Configuration;
using BrokeragePlatform.SharedApplication.Wrappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Infrastructure.Persistence.Contexts;

public class AppllicationDbContext : DbContext, IAppDbContext
{
    public AppllicationDbContext(DbContextOptions<AppllicationDbContext> options) : base(options)
    {
        
    }

    public DbSet<Order> Orders { get; set; }

    public Task<Result> TrySaveChangesAsync(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration<Order>(new OrderConfiguration());
        
        base.OnModelCreating(modelBuilder);
    }

    Task IAppDbContext.SaveChangesAsync(CancellationToken ct)
    {
        return SaveChangesAsync(ct);
    }

    //DbSet<> IAppDbContext.Set<TEntity>()
    //{
    //    throw new NotImplementedException();
    //}
}
