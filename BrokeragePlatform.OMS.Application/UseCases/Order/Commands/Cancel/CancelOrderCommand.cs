using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Commands.Cancel
{
    public class CancelOrderCommand : IRequest<Result<Domain.Entities.Orders.Order>>
    {
        public Guid Id { get; set; }
    }
}
