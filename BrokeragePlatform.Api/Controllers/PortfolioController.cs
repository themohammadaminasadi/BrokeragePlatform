using Asp.Versioning;
using BrokeragePlatform.Api.Extensions;
using BrokeragePlatform.Api.Wrappers;
using BrokeragePlatform.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenTelemetry.Trace;

namespace BrokeragePlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioService _portfolioService;

        public PortfolioController(IPortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }



        [ApiVersion(1)]
        [HttpPost()]
        public async Task<IActionResult> ReserveQuantity(Guid investorId, int symbolId, long amount)
        {
            try
            {
                var reservedQuantity = await _portfolioService.ReserveQuantity(investorId, symbolId, amount);
                return Result.Success<long>(reservedQuantity,System.Net.HttpStatusCode.OK).ToActionResult();
            }
            catch (Exception ex)
            {
                return Result.Failure<long>(new Error("Internal.Error", "An internal error occurred")).ToActionResult();
            }
        }
    }
}
