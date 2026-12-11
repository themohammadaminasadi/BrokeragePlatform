using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Queris.Get
{
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, Result<Domain.Entities.Orders.Order>>
    {
        private readonly IOrderService _orderService;

        public GetOrderQueryHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<Result<Domain.Entities.Orders.Order>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {

            var order = await _orderService.GetAsync(request.Id);

            if (order is null)
            {
                return Result.Failure<Domain.Entities.Orders.Order>(
                    new Error("Order.NotFound", "Order was not found"),
                    System.Net.HttpStatusCode.NotFound);
            }

            return Result.Success<Domain.Entities.Orders.Order>(
                order,
                System.Net.HttpStatusCode.OK);


        }
    }
}
