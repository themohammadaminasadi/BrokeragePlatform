
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts
{
    public class AppllicationDbContext : DbContext
    {
        public AppllicationDbContext(DbContextOptions<AppllicationDbContext> options) : base(options)
        {
            
        }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        
            base.OnModelCreating(modelBuilder);
        }
    }
}
