using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.OrderBook.Query.Get
{
    public class GetOrderBookCommandHandler : IRequestHandler<GetOrderBookCommand, Domain.Entities.OrderBook>
    {
        private readonly Interfaces.IOrderBookService _orderBookService;
        private readonly IValidator<GetOrderBookCommand> _validator;
        public GetOrderBookCommandHandler(IOrderBookService orderBookService, IValidator<GetOrderBookCommand> validator)
        {
            _orderBookService = orderBookService;
            this._validator = validator;
        }
        public async Task<Domain.Entities.OrderBook> Handle(GetOrderBookCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            return await _orderBookService.Get(request.SymbolId, request.MarketId);
        }
    }
}
