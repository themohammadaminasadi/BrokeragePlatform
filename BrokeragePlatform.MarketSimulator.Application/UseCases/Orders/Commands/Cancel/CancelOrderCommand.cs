using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.Cancel
{
    public class CancelOrderCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
    }
}
