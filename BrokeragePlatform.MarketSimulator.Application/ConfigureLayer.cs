using BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;


namespace BrokeragePlatform.Application
{
    public static class ConfigureLayer
    {
        public static IServiceCollection AddApplication(this IServiceCollection service)
        {
            service.AddValidatorsFromAssembly(typeof(CreateOrderCommandValidator).Assembly);

            return service;
        }
    }
}
