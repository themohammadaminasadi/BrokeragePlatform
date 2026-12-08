using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Queries.GetOrder
{
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, Result>
    {
        private readonly IOrderService _orderService;
        private readonly IValidator<GetOrderQuery> _validator;

        public GetOrderQueryHandler(IOrderService orderService, IValidator<GetOrderQuery> validator)
        {
            _orderService = orderService;
            _validator = validator;
        }

        public async Task<Result> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {

            var ValidationResult = await _validator.ValidateAsync(request, cancellationToken);

            var erros = string.Join(", ", ValidationResult.Errors.Select(e => e.ErrorMessage));

            var Order = await _orderService.GetAsync(request.orderId);

            if (Order is null)
            {
                return Result.Failure<Order>(
                    Error.Validation,erros);
            }

            // Step 4: Success
            return Result.Success(Order);
        }
    }
}
