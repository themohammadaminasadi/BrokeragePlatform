using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Commands.Cancel
{
    public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, Result<Domain.Entities.Orders.Order>>
    {
        private readonly IOrderService _orderService;

        public CancelOrderCommandHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<Result<Domain.Entities.Orders.Order>> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetAsync(request.Id);

            if (order == null)
                return Result.Failure<Domain.Entities.Orders.Order>(
                    new Error("Order.NotFound", "Order was not found"),
                    HttpStatusCode.NotFound);
        


           var result = await _orderService.Cancel(request.Id);

            return Result.Success<Domain.Entities.Orders.Order>(result, HttpStatusCode.Accepted);
        }
    }
}
