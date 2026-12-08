using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.UpdateStatus
{
    public class UpdateStatusCommandHandler : IRequestHandler<UpdateStatusCommand, bool>
    {
        private readonly IOrderService _orderService;
        private readonly IValidator<UpdateStatusCommand> _validator;

        public UpdateStatusCommandHandler(IOrderService orderService, IValidator<UpdateStatusCommand> validator)
        {
            _orderService = orderService;
            _validator = validator;
        }


        public async Task<bool> Handle(UpdateStatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetAsync(request.OrderId);

            if (order == null)
                return false;

            return await _orderService.UpdateStatus(order, request.Status);
        }
    }
}
