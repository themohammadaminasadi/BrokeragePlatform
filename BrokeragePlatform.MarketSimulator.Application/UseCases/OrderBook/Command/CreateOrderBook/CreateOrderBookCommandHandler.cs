using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.OrderBook.Command.CreateOrderBook
{
    public class CreateOrderBookCommandHandler : IRequestHandler<CreateOrderBookCommand>
    {
        private readonly IOrderBookService _orderBookService;
        public CreateOrderBookCommandHandler(IOrderBookService orderBookService)
        {
            _orderBookService = orderBookService;
        }
        public async Task Handle(CreateOrderBookCommand request, CancellationToken cancellationToken)
        {
            await _orderBookService.Create(request.item);
        }
    }
}
