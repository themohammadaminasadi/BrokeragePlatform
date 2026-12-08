using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.SymbolId).GreaterThan(0);
            RuleFor(x => x.MarketId).GreaterThan(0);
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.Quantity).GreaterThan(0);
            RuleFor(x => x.TradingAccountId).GreaterThan(0);
        }   
    }
}
