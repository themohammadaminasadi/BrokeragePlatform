using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Symbol.Command.AddSymbol
{
    public class AddSymbolCommand : IRequest<bool>
    {
        public List<GetSymbolResponse> dtos { get; set; }
    }
}
