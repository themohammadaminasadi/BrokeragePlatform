using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Query.GetByCode
{
    public class GetByCodeQueryHandler : IRequestHandler<GetByCodeQuery, Result>
    {
        private readonly IMarketService _marketRepository;
        private readonly IValidator<GetByCodeQuery> _validator;

        public GetByCodeQueryHandler(IMarketService marketRepository, IValidator<GetByCodeQuery> validator)
        {
            _marketRepository = marketRepository;
            _validator = validator;
        }

        public async Task<Result> Handle(GetByCodeQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            var ResultInfra =  await _marketRepository.GetByCodeAsync(request.Code);

            var erros = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));

            if (ResultInfra is null)
            {
                return Result.Failure(Error.Validation, erros);
            }

            return Result.Success(ResultInfra);

        }
    }
}
