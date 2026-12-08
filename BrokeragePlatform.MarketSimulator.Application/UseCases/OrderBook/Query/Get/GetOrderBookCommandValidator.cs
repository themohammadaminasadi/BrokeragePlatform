using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.OrderBook.Query.Get
{
    public class GetOrderBookCommandValidator : AbstractValidator<GetOrderBookCommand>
    {
        public GetOrderBookCommandValidator()
        {
            RuleFor(x => x.SymbolId).GreaterThan(0).WithMessage("شناسه نماد معتبر نمی باشد");    
            RuleFor(x => x.MarketId).GreaterThan(0).WithMessage("شناسه بازار معتبر نمی باشد");    
        }
    }
}
