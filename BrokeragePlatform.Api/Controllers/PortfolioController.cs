using BrokeragePlatform.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioService _portfolioService;

        public PortfolioController(IPortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveQuantity(Guid investorId, int symbolId, long amount)
        {
            try
            {
                var reservedQuantity = await _portfolioService.ReserveQuantity(request.InvestorId, request.SymbolId, request.Amount);
                return Ok(reservedQuantity);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
