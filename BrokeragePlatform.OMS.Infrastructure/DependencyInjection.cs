using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using BrokeragePlatform.OMS.Infrastructure.ExternalServices;
using BrokeragePlatform.OMS.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.OMS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
        services.AddHttpClient<IInvestorApiClient, InvestorApiClient>();
        services.AddHttpClient<ISymbolApiClient, SymbolApiClient>();
        services.AddHttpClient<IWalletApiClient, WalletApiClient>();

        return services;
    }
}