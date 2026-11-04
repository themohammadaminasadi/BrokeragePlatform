using Asp.Versioning;
using BrokeragePlatform.Api.ViewModels.Market;
using BrokeragePlatform.Application.Interfaces.Symbol;
using BrokeragePlatform.Domain.Entities.Market;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class SymbolController : ControllerBase
    {
        private readonly ISymbolService _symbolService;
        public SymbolController(ISymbolService symbolService)
        {
            _symbolService = symbolService;
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddSymbolRequest model)
        {
            var symbol = Symbol.Create(model.Name, model.Code, model.MarketId, model.SymbolStatus);

            var Result = await _symbolService.Add(symbol);

            return Ok(Result);
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var symbol = await _symbolService.GetAsync(id);

            return Ok(symbol);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var symbols = await _symbolService.GetAllAsync();
            return Ok(symbols);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var symbol = await _symbolService.Delete(id);

            return Ok(symbol);
        
        }

        
    }
}
