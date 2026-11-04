using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Infrastructure.Persistence.Configurations;
using BrokeragePlatform.Infrastructure.Persistence.Configurations.Market;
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

        public DbSet<Investor> Investors { get; set; }
        public DbSet<SymbolDetails> SymbolDetails { get; set; }
        public DbSet<IndividualInvestor> IndividualInvestor { get; set; }
        public DbSet<LegalInvestor> LegalInvestor { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<Symbol> Symbols { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Investor>(new InverstorConfiguration());
            modelBuilder.ApplyConfiguration<IndividualInvestor>(new IndividualInvestorConfiguration());
            modelBuilder.ApplyConfiguration<LegalInvestor>(new LegalInvestorConfiguration());
            modelBuilder.ApplyConfiguration<Market>(new MarkertConfiguration());
            modelBuilder.ApplyConfiguration<Symbol>(new SymbolConfiguration());
            modelBuilder.ApplyConfiguration<SymbolDetails>(new SymbolDetailConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
