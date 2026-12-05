using BrokeragePlatform.MarketSimulator.Api.Extensions;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.CreateOrders;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Queries.GetOrder;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.MarketSimulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        //Remove : 
        private readonly IOrderService _orderService;
        private readonly ISender _sender;
        public OrderController(IOrderService orderService,ISender sender)
        {
            _orderService = orderService;
            _sender = sender;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Post(CreateOrderCommand command,CancellationToken ct)
        {
            var Result = await _sender.Send(command,ct);
            
            if (!Result)
            {
                return Wrappers.Result
                  .Failure<bool>(new Wrappers.Error("Order.BadRequest", "Order could not be created."), HttpStatusCode.NotFound)
                  .ToActionResult();
            }

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Get(GetOrderQuery command)
        {
            var Order = await _sender.Send(command);
            
            if (Order == null)
                return BadRequest();

            return Ok(Order);
        }
    }
}
