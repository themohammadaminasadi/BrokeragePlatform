using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Query.GetByCode
{
    public class GetByCodeQueryValidator : AbstractValidator<GetByCodeQuery>
    {
        public GetByCodeQueryValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithMessage("کد بازار نمی تواند خالی باشد");
        }
    }
}
