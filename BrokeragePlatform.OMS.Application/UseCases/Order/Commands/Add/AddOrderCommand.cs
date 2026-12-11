using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.SharedApplication.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.UseCases.Order.Commands.Add
{
    public class AddOrderCommand : IRequest<Result<Guid>>
    {
        public Guid InvestorId { get; set; }
        public int SymbolId { get; set; }
        public Guid TradingAccountId { get; set; }
        public OrderSide Side { get; set; }
        public TimeInForce TimeInForce { get; set; }
        public OrderType Type { get; set; }
        public long Quantity { get; set; }

        public long Price { get; set; }

    }
}
