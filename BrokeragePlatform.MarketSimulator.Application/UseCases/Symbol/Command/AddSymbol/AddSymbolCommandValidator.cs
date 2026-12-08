using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Symbol.Command.AddSymbol
{
    public class AddSymbolCommandValidator : AbstractValidator<AddSymbolCommand>
    {
        public AddSymbolCommandValidator()
        {
            
        }
    }
}
