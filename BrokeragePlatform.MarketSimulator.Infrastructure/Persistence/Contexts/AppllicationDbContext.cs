
using BrokeragePlatform.MarketSimulator.Domain.Entities;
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

        public DbSet<MarketTradingSchedule> MarketTradingSchedules { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<MarketSession> MarketSessions { get; set; }
        public DbSet<Symbol> Symbols { get; set; }
        public DbSet<SymbolDetails> SymbolDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        

            base.OnModelCreating(modelBuilder);
        }
    }
}
