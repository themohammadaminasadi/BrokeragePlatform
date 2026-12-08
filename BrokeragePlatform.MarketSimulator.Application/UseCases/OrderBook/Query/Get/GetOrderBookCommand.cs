using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.OrderBook.Query.Get
{
    public class GetOrderBookCommand : IRequest<Domain.Entities.OrderBook>
    {
        public int SymbolId { get; set; }
        public int MarketId { get; set; }
    }
}
