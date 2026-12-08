using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.CancelMarket
{
    public class CancelMarketCommand : IRequest<Result>
    {
        public int MarketId { get; set; }
        public DateOnly Day { get; set; }
    }
}
