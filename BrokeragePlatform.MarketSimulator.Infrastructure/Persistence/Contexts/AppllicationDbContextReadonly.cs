using BrokeragePlatform.MarketSimulator.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts
{
    public class AppllicationDbContextReadonly : DbContext
    {
        public AppllicationDbContextReadonly(DbContextOptions<AppllicationDbContext> options):base(options)
        {
            
        }
        public DbSet<Order> Orders { get; set; }

        public override int SaveChanges()
            => throw ReadOnlyException();

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
            => throw ReadOnlyException();

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => throw ReadOnlyException();

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
            => throw ReadOnlyException();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            base.OnModelCreating(modelBuilder);
        }



        private static InvalidOperationException ReadOnlyException()
            => new($"{nameof(AppllicationDbContextReadonly)} is read-only; use {nameof(AppllicationDbContext)} to write");


    }
}
