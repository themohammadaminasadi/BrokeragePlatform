using Asp.Versioning;
using BrokeragePlatform.Api.ViewModels.Market;
using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class MarketController : ControllerBase
    {
        private IMarketService _marketService;
        public MarketController(MarketService marketService)
        {
            _marketService = marketService;
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddMarketRequest model)
        {
            var market = new Market(model.Code, model.Name, model.IsActive);

            var Result = await _marketService.Add(market);

            return Ok(Result);
        }

        public async Task<IActionResult> Get(int marketId)
        {
            var Market = await _marketService.GetAsync(marketId);

            if (Market is null)
                return NotFound("");

            return Ok(Market);
        }

        public async Task<IActionResult> GetAll()
        {
            var Markets = await _marketService.GetAllAsync();

            return Ok(Markets);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var Result = await _marketService.Delete(id);

            return Ok(Result);
        }
        
    }
}
