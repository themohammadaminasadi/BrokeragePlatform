using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.AddMarket
{
    public class AddMarketCommand : IRequest<Result>
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }
    }
}
