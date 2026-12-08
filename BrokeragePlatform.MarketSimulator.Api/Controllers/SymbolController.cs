using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices;
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices.ExternalServices;
using BrokeragePlatform.OMS.Infrastructure.ExternalServices;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.MarketSimulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SymbolController : ControllerBase
    {
        private readonly MarketSimulator.Application.Interfaces.ExternalServices.ExternalServices.ISymbolApiClient _symbolApiClient;
        private readonly ISymbolService _symbolService;
        private readonly ISender _sender;
        public SymbolController(ISymbolApiClient symbolApiClient, ISymbolService symbolService, ISender sender)
        {
            _symbolApiClient = symbolApiClient;
            _symbolService = symbolService;
            _sender = sender;
        }
        

        [HttpPost]
        public async Task<IActionResult> ImportSampleDataMarket()
        {
            var response = await _symbolApiClient.GetSymbols();

            var result = await _symbolService.Add(response);

            if (!result)
                return BadRequest("ذخیره اطلاعات تقویم با مشکل مواجه شد.");

            return Ok("اطلاعات تقویم با موفقیت ذخیره شد.");
        }
    }
}
