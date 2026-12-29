
using BrokeragePlatform.MarketSimulator.Application.Behaviors;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.MarketSimulator.Infrastructure.Services;
using BrokeragePlatform.MarketSimulator.Infrastructure.SignalR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure
{
    public static class ConfigureLayer 
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,string connectionString)
        {
            // current assembly : 
            Assembly applicationAssembly = Assembly.GetExecutingAssembly();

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

            //این کد به MediatR می‌گوید
            //تمام Handlerهای مربوط به IRequestHandler
            //و سایر سرویس‌های قابل‌شناسایی MediatR را در اسمبلی applicationAssembly پیدا کند
            //و در Dependency Injection ثبت کند.
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(applicationAssembly);

                //یک Pipeline Behavior به MediatR اضافه می‌کند که قبل از اجرای Handler، درخواست را اعتبارسنجی می‌کند.
                configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddDbContext<AppllicationDbContext>(options =>
                    options.UseSqlServer(connectionString));

            //تمام Validatorهای موجود در اسمبلی مشخص‌شده را پیدا کرده و
            //در Dependency Injection ثبت می‌کند.
            services.AddValidatorsFromAssemblies(
            new[] { applicationAssembly },
            includeInternalTypes: true);

            services.AddScoped<IMarketService, MarketService>();
            services.AddScoped<IOrderBookService,OrderBookService>();
            services.AddScoped<IOrderService,OrderService>();
            services.AddScoped<ISymbolService,SymbolService>();

            return services;
        }
    }
}
