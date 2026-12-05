using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Queries.GetOrder
{
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, Order>
    {
        private readonly IOrderService _orderService;

        public GetOrderQueryHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<Order> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {

            if (request.orderId <= 0)
            {
                throw new ArgumentException(""); //Move To GetOrderQueryValidator
            }
            var Order = await _orderService.GetAsync(request.orderId);

            return Order;
        }
    }
}
