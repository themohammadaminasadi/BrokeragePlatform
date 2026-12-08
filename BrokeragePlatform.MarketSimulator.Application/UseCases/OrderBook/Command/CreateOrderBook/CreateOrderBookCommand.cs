using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.OrderBook.Command.CreateOrderBook
{
    public class CreateOrderBookCommand : IRequest
    {
        public Domain.Entities.OrderBook item { get; set; }
    }
}
