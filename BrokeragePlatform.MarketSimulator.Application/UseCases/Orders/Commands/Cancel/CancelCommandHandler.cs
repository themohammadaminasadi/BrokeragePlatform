using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.Cancel
{
    public class CancelCommandHandler : IRequestHandler<CancelOrderCommand, bool>
    {
        private readonly IOrderService _orderService;
        public CancelCommandHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }
        public async Task<bool> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetAsync(request.OrderId);

            if (order == null)
                return false;

            return await _orderService.Cancel(order);
        }
    
    }
}
