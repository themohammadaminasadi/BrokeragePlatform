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

        public GetByCodeQueryHandler(IMarketService marketRepository)
        {
            _marketRepository = marketRepository;
            
        }

        public async Task<Result> Handle(GetByCodeQuery request, CancellationToken cancellationToken)
        {

            var ResultInfra =  await _marketRepository.GetByCodeAsync(request.Code);
            return Result.Success(ResultInfra);

        }
    }
}
