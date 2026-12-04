using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure
{
    public static class ConfigureLayer 
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,string connectionString)
        {
            services.AddDbContext<AppllicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}
