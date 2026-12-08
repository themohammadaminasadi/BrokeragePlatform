using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.CancelMarket
{
    public class CancelMarketCommandHandler : IRequestHandler<CancelMarketCommand, Result>
    {
        private readonly IMarketService _marketService;
        private readonly IValidator<CancelMarketCommand> _validator;
        public CancelMarketCommandHandler(IMarketService marketService, IValidator<CancelMarketCommand> validator)
        {
            _marketService = marketService;
            _validator = validator;
        }
        public async Task<Result> Handle(CancelMarketCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));

                return Result.Failure(Error.Validation, errors);
            }

            var ResultDatabase =await _marketService.Cancell(request.MarketId, request.Day);
            if (!ResultDatabase)
            {
                return Result.Failure(Error.MarketNotFound, "Market not found.");
            }

            return Result.Success($"جلسه بازار {request.MarketId} در روز {request.Day} کنسل شد.");

        }
    }
}
