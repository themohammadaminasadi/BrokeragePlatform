

using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.OMS.Infrastructure.Persitence.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence.Contexts
{
    public class AppllicationDbContext : DbContext
    {
        public AppllicationDbContext(DbContextOptions<AppllicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Order> Orders { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Order>(new OrderConfiguration());
            
            base.OnModelCreating(modelBuilder);
        }
    }
}
