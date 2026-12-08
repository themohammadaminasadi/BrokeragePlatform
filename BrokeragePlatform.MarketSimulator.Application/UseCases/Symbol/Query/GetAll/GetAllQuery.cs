using BrokeragePlatform.Contracts.MarketData;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Symbol.Query.GetAll
{
    public class GetAllQuery : IRequest<List<SymbolDto>>
    {
        public List<SymbolDto> dto { get; set; }
    }
}
