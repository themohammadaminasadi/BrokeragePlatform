using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Queries.GetOrder
{
    public class GetOrderQuery : IRequest<Order>
    {
        public int orderId { get; set; }
    }
}
