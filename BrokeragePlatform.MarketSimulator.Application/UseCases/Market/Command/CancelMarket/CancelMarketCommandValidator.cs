using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.CancelMarket
{
    public class CancelMarketCommandValidator : AbstractValidator<CancelMarketCommand>
    {
        public CancelMarketCommandValidator()
        {
            RuleFor(x => x.MarketId).GreaterThan(0).WithMessage("شناسه بازار معتبر نمی باشد");
            RuleFor(x => x.Day).NotEmpty().WithMessage("تاریخ بازار معتبر نمی باشد");
        }
    }
}
