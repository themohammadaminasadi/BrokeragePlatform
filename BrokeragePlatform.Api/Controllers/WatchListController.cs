using Asp.Versioning;
using BrokeragePlatform.Application.Interfaces.WatchLists;
using BrokeragePlatform.Domain.Entities.Watchlist;
using BrokeragePlatform.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.Api.Controllers
{

    [ApiController]
    [ApiVersion(1)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class WatchListController : ControllerBase
    {
        private readonly IWatchListService _watchListService;
        public WatchListController(IWatchListService watchListService)
        {
            _watchListService = watchListService;
        }
        [HttpPost]
        public async Task<IActionResult> AddWatchList([FromBody] string name , Guid investorId)
        {
            WatchList watchList = WatchList.Create(name, investorId);   
            await _watchListService.Add(watchList);
            return Ok();

            //Refactor With Result Wrapper  And CQRS
        }
        
        [HttpGet]
        public async Task<IActionResult> GetWatchList([FromBody] int id)
        {
            var watchList = await _watchListService.GetAsync(id);
            return Ok(watchList);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllWatchList()
        {
            var watchLists = await _watchListService.GetAllAsync();
            return Ok(watchLists);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWatchList([FromBody] int id)
        {
            var result = await _watchListService.Delete(id);
            return Ok(result);
        }
        
        [HttpPut]
        public async Task<IActionResult> UpdateWatchList([FromBody] int id, string name)
        {
            var watchList = await _watchListService.GetAsync(id);
            if (watchList == null)
                return NotFound();
            //Edit WatchList Name   
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> AddSymbolToWatchList([FromBody] int watchListId, int symbolId)
        {
            var result = await _watchListService.AddSymbolToWatchList(watchListId, symbolId);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveSymbolFromWatchList([FromBody] int watchListId, int symbolId)
        {
            //var result = await _watchListService.RemoveSymbolFromWatchList(watchListId, symbolId);
            //return Ok(result);
            return Ok();
        }
    }
}
