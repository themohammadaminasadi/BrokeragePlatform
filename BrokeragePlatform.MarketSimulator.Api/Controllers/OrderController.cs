using BrokeragePlatform.MarketSimulator.Api.Extensions;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.MarketSimulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Post(int SymbolId, int MarketId, long Price, long Quantity, string NationalCode, int TradingAccountId, OrderSide Side
            , long FilledQuantity, OrderStatus Status)
        {
            var Order = new Application.Dtos.Order.CreateOrderRequest
            {
                SymbolId = SymbolId,
                MarketId = MarketId,
                Price = Price,
                Quantity = Quantity,
                NationalCode = NationalCode,
                TradingAccountId = TradingAccountId,
                Side = Side,
                FilledQuantity = FilledQuantity,
                CreatedAt = DateTime.UtcNow,
                Status = Status
            };

            var Result = await _orderService.Create(Order);

            if (!Result)
            {
                return Wrappers.Result
                  .Failure<bool>(new Wrappers.Error("Order.BadRequest", "Order could not be created."), HttpStatusCode.NotFound)
                  .ToActionResult();
            }

            return Ok();
        }
    }
}
