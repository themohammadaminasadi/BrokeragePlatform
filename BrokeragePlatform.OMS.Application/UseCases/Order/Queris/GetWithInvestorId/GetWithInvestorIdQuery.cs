using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Queris.GetWithInvestorId
{
    public class GetWithInvestorIdQuery : IRequest<Result<Domain.Entities.Orders.Order>>
    {
        public Guid InvestorId { get; set; }
    }
}
