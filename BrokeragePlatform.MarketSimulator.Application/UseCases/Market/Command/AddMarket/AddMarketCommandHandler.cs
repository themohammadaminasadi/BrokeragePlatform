using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.AddMarket
{
    public class AddMarketCommandHandler : IRequestHandler<AddMarketCommand, Result>
    {
        private readonly IMarketService _marketService;
        
        public AddMarketCommandHandler(IMarketService marketService)
        {
            _marketService = marketService;
        
        }
        public async Task<Result> Handle(AddMarketCommand request, CancellationToken cancellationToken)
        {
        

            var Item = Domain.Entities.Market.CreateMarket(request.Name, request.Code, request.IsActive); 

            var ResultDataBase = await _marketService.Add(Item);

            if (ResultDataBase <= 0)
                return Result.Failure(Error.Validation,"Failed to add market");

            return Result.Success();
        }
    }
}
