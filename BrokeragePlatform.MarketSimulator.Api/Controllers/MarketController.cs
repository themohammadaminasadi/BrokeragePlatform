using BrokeragePlatform.MarketSimulator.Api.Extensions;
using BrokeragePlatform.MarketSimulator.Api.Wrappers;
using BrokeragePlatform.MarketSimulator.Application.Dtos.Market;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.MarketSimulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketController : ControllerBase
    {
        private readonly IMarketService _marketService;
        public MarketController(IMarketService marketSerivce)
        {
            _marketService = marketSerivce;
        }
        [HttpGet]
        public async Task<IActionResult> GetByCode(string code)
        {
            var market = await _marketService.GetByCodeAsync(code);

            if (market is null)
                return Wrappers.Result
                    .Failure<bool>(Error.MarketNotFound, HttpStatusCode.NotFound)
                    .ToActionResult();

            return Ok(market);
        }

        [HttpPost]
        public async Task<IActionResult> Add(string code , string name , bool isActive)
        {
            AddMarketRequest request = new AddMarketRequest
            {
                Name = name,
                Code = code,
                IsActive = isActive
            };
            var marketId = await _marketService.Add(request);

            if (marketId > 0)
            {
                return Wrappers.Result.Success(marketId).ToActionResult();
            }

            return BadRequest();
        }

        //Active Market 

        //DeActive Market 
    }
}
