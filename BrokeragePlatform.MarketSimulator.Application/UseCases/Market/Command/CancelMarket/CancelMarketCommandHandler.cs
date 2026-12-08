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
        
        public CancelMarketCommandHandler(IMarketService marketService)
        {
            _marketService = marketService;
        }
        public async Task<Result> Handle(CancelMarketCommand request, CancellationToken cancellationToken)
        {
            var ResultDatabase =await _marketService.Cancell(request.MarketId, request.Day);
            if (!ResultDatabase)
            {
                return Result.Failure(Error.MarketNotFound, "Market not found.");
            }

            return Result.Success($"جلسه بازار {request.MarketId} در روز {request.Day} کنسل شد.");

        }
    }
}
