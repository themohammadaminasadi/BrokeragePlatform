
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.MarketSimulator.Infrastructure.Services;
using BrokeragePlatform.MarketSimulator.Infrastructure.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure
{
    public static class ConfigureLayer 
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,string connectionString)
        {
            bool develop = true;

            //if (develop)
            //{
            //    services.AddDbContext<AppllicationDbContext>(options =>
            //        options.UseInMemoryDatabase("AppllicationDbContextInMemory"));
            //}
            //else
            //{
            //    services.AddDbContext<AppllicationDbContext>(options =>
            //        options.UseSqlServer(connectionString));
            //}

            services.AddDbContext<AppllicationDbContext>(options =>
                    options.UseSqlServer(connectionString));

            services.AddScoped<IMarketService, MarketService>();
            services.AddScoped<IOrderBookService,OrderBookService>();
            services.AddScoped<IOrderService,OrderService>();
            services.AddScoped<ISymbolService,SymbolService>();

            return services;
        }
    }
}
