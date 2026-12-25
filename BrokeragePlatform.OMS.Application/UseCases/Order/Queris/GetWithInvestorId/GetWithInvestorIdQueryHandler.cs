using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Queris.GetWithInvestorId
{
    public class GetWithInvestorIdQueryHandler : IRequestHandler<GetWithInvestorIdQuery, Result<Domain.Entities.Orders.Order>>
    {
        private readonly IOrderService _orderService;

        public GetWithInvestorIdQueryHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<Result<Domain.Entities.Orders.Order>> Handle(GetWithInvestorIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetWithInvestorId(request.InvestorId);
            return Result.Success<Domain.Entities.Orders.Order>(
                order,System.Net.HttpStatusCode.OK);


        }
    }
}
