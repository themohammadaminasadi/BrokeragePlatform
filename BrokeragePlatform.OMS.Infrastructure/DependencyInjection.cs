using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using BrokeragePlatform.OMS.Infrastructure.ExternalServices;
using BrokeragePlatform.OMS.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.OMS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace BrokeragePlatform.OMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppllicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IOrderService, OrderService>();

        // External API Clients

        services.AddHttpClient<IInvestorApiClient, InvestorApiClient>(
           client =>
           {
               client.BaseAddress = new Uri(
                   configuration["Services:InvestorApi"]!);

               client.Timeout = Timeout.InfiniteTimeSpan;
           })
           .AddStandardResilienceHandler(options =>
           {
               options.CircuitBreaker.FailureRatio = 0.5;

               options.CircuitBreaker.MinimumThroughput = 5;

               options.CircuitBreaker.SamplingDuration =
                   TimeSpan.FromSeconds(30);

               options.CircuitBreaker.BreakDuration =
                   TimeSpan.FromSeconds(15);

               options.Retry.DisableForUnsafeHttpMethods();
           });

        


        services.AddHttpClient<ISymbolApiClient, SymbolApiClient>();
        services.AddHttpClient<IWalletApiClient, WalletApiClient>();

        return services;
    }
}