using BrokeragePlatform.MarketSimulator.Application.Behaviors;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;


namespace BrokeragePlatform.Application
{
    public static class ConfigureLayer
    {
        public static IServiceCollection AddApplication(this IServiceCollection service)
        {
            service.AddValidatorsFromAssembly(typeof(CreateOrderCommandValidator).Assembly);

            service.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(LoggingBehavior<,>).Assembly);

                cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));

            });

            return service;
        }
    }
}
