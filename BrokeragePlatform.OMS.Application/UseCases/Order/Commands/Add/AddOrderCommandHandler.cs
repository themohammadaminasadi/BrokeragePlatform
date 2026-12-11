using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Domain.ValueObjects;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Commands.Add
{
    public class AddOrderCommandHandler : IRequestHandler<AddOrderCommand, Result<Guid>>
    {
        private readonly IOrderService _orderService;

        public AddOrderCommandHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<Result<Guid>> Handle(AddOrderCommand request, CancellationToken cancellationToken)
        {
            var order = Domain.Entities.Orders.Order.Create(request.InvestorId,
                request.TradingAccountId, request.SymbolId, request.Side,OrderQuantity.Create(request.Quantity),
                request.Price, request.Type, request.TimeInForce);
            
            var result =  await _orderService.Add(order);

            return Result.Create<Guid>(result);
        }
    }
}
