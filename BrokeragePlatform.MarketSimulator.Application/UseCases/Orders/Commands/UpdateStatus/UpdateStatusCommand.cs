using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.UpdateStatus
{
    public class UpdateStatusCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }
    }
}
