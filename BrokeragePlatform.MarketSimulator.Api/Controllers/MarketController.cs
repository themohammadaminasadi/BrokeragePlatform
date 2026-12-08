using BrokeragePlatform.MarketSimulator.Api.Extensions;
using BrokeragePlatform.MarketSimulator.Api.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Dtos.Market;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.AddMarket;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Command.CancelMarket;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Query.GetByCode;
using BrokeragePlatform.MarketSimulator.Application.UseCases.Orders.Commands.Cancel;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.MarketSimulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly IMarketService _marketService;
        public MarketController(IMarketService marketSerivce, ISender sender)
        {
            _marketService = marketSerivce;
            _sender = sender;
        }
        [HttpGet("GetByCode")]
        public async Task<IActionResult> Get(GetByCodeQuery query)
        {
            var result = await _sender.Send(query);

            return result.ToActionResult();
        }


        [HttpPost("Cancel")]
        public async Task<IActionResult> Post([FromBody]CancelMarketCommand command)
        {
            var result = await _sender.Send(command);

            return result.ToActionResult();
        }   

        [HttpPost("Add")]
        public async Task<IActionResult> Post([FromBody]AddMarketCommand command)
        {
            
            var result = await _sender.Send(command);

            return result.ToActionResult();
        }

        //Active Market 

        //DeActive Market 
    }
}
