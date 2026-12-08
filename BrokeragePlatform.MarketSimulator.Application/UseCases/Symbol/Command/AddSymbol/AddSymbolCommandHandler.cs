using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Symbol.Command.AddSymbol
{
    public class AddSymbolCommandHandler : IRequestHandler<AddSymbolCommand, bool>
    {
        private readonly ISymbolService _symbolService;
        public AddSymbolCommandHandler(ISymbolService symbolService)
        {
            _symbolService = symbolService;
        }
        public async Task<bool> Handle(AddSymbolCommand request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request.dtos);

            if (request.dtos.Count == 0)
                return false;

            return await _symbolService.Add(request.dtos);


         
        }
    }
}
