using BrokeragePlatform.Domain.ValueObjects;
using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result>
    {
        private readonly IOrderService _orderService;
        private readonly IValidator<CreateOrderCommand> _validator;

        public CreateOrderCommandHandler(IOrderService orderService, IValidator<CreateOrderCommand> validator)
        {
            _orderService = orderService;
            _validator = validator;
        }

        public async Task<Result> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var ValidationResult = await _validator.ValidateAsync(request, cancellationToken);

            
           var errors = string.Join(", ", ValidationResult.Errors.Select(e => e.ErrorMessage)); 


            var O = Order.Create(request.SymbolId,request.MarketId,request.Price,
                request.Quantity,request.TradingAccountId,request.Side);

            var ResultInfra = await _orderService.Create(O);

            if (!ResultInfra)
            {
                return Result.Failure(Error.Validation, errors);
            }

            return Result.Success(ResultInfra);
        }
    }
}
