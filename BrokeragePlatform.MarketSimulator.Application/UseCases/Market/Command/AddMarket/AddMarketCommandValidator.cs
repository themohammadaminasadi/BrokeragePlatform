using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.AddMarket
{
    public class AddMarketCommandValidator : AbstractValidator<AddMarketCommand>
    {
        public AddMarketCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithMessage("کد بازار نمی تواند خالی باشد");
            RuleFor(x => x.Name).NotEmpty().WithMessage("نام بازار نمی تواند خالی باشد");
            RuleFor(x => x.IsActive).NotNull().WithMessage("وضعیت بازار نمی تواند خالی باشد");
        }
    }
}
