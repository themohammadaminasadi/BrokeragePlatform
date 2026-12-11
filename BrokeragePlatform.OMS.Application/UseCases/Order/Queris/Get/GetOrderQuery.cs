using BrokeragePlatform.SharedApplication.Wrappers;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Queris.Get
{
    public class GetOrderQuery : IRequest<Result<Domain.Entities.Orders.Order>>
    {
        public Guid Id { get; set; }
    }
}
