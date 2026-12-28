using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Domain.Entities.Portfolio;

//using BrokeragePlatform.Domain.Entities.Orders;
using BrokeragePlatform.Domain.Entities.Wallet;
using BrokeragePlatform.Domain.Entities.Watchlist;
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
        public DbSet<WatchList> WatchLists { get; set; }
        public DbSet<WatchListItem> WatchListItems { get; set; }
        public DbSet<TradingAccount> TradingAccounts { get; set; }
        public DbSet<SymbolDetails> SymbolDetails { get; set; }
        public DbSet<IndividualInvestor> IndividualInvestor { get; set; }
        public DbSet<LegalInvestor> LegalInvestor { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<Symbol> Symbols { get; set; }
        //public DbSet<Order> Orders { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Investor>(new InverstorConfiguration());
            modelBuilder.ApplyConfiguration<IndividualInvestor>(new IndividualInvestorConfiguration());
            modelBuilder.ApplyConfiguration<LegalInvestor>(new LegalInvestorConfiguration());
            //modelBuilder.ApplyConfiguration<Order>(new OrderConfiguration());
            modelBuilder.ApplyConfiguration<Market>(new MarkertConfiguration());
            modelBuilder.ApplyConfiguration<Symbol>(new SymbolConfiguration());
            modelBuilder.ApplyConfiguration<SymbolDetails>(new SymbolDetailsConfiguration());
            modelBuilder.ApplyConfiguration<Wallet>(new WalletConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
