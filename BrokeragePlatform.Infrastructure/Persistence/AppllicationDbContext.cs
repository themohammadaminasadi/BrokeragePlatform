using BrokeragePlatform.Domain.Models.Investors;
using BrokeragePlatform.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence
{
    public class AppllicationDbContext : DbContext
    {
        public AppllicationDbContext(DbContextOptions<AppllicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Investor> Investors { get; set; }
        public DbSet<IndividualInvestor> IndividualInvestor { get; set; }
        public DbSet<LegalInvestor> LegalInvestor { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Investor>(new InverstorConfiguration());
            modelBuilder.ApplyConfiguration<IndividualInvestor>(new IndividualInvestorConfiguration());
            modelBuilder.ApplyConfiguration<LegalInvestor>(new LegalInvestorConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
