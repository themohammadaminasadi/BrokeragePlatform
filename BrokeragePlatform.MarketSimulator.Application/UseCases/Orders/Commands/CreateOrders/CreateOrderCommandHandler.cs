using BrokeragePlatform.Domain.ValueObjects;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, bool>
    {
        private readonly IOrderService _orderService;

        public CreateOrderCommandHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<bool> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var O = Order.Create(request.SymbolId,request.MarketId,request.Price,
                request.Quantity,request.TradingAccountId,request.Side);

            var Result = await _orderService.Create(O);

            return true;
        }
    }
}
