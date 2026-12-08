using BrokeragePlatform.Contracts.MarketData;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Symbol.Query.GetAll
{
    
    public class GetAllQueryHandler : IRequestHandler<GetAllQuery, List<SymbolDto>>
    {
        private readonly ISymbolService _symbolService;
        public GetAllQueryHandler(ISymbolService symbolService)
        {
            _symbolService = symbolService;
        }
        public async Task<List<SymbolDto>> Handle(GetAllQuery request, CancellationToken cancellationToken)
        {
            return await _symbolService.GetAllAsync();
        }
    }
}
