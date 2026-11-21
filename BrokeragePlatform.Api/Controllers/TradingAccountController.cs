using Asp.Versioning;
using BrokeragePlatform.Api.Dtos;
using BrokeragePlatform.Api.Extensions;
using BrokeragePlatform.Api.Wrappers;
using BrokeragePlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [ApiVersion(2)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class TradingAccountController : ControllerBase
    {
        private IInvestorService _investorService;
        private ITradingAccountService _tradingAccountService;
        public TradingAccountController(IInvestorService investorService,
            ITradingAccountService tradingAccountService)
        {
            _investorService = investorService;
            _tradingAccountService = tradingAccountService;
        }

        [HttpGet]
        public async Task<IActionResult> OrderEligibility(CheckOrderEligibilityRequest dto)
        {
            var ExistsInvestor = await _investorService.ExistsInvestor(dto.InvestorId);
            
            if (!ExistsInvestor)
                return Wrappers.Result.
                    Failure<bool>(Error.InvestorNotFound, HttpStatusCode.NotFound)
                    .ToActionResult();



            var ActiveInvestor = await _investorService.IsActive(dto.InvestorId);
            if (!ActiveInvestor)
                return Wrappers.Result
                    .Failure<bool>(Error.InevstorNotActive, HttpStatusCode.BadRequest)
                    .ToActionResult();

            //Exists Trading Account ? 

            var tradinAccount = await _tradingAccountService.GetAsync(dto.InvestorId);
            if (tradinAccount ==null)
            {
                return Wrappers.Result
                    .Failure(new Error("TradinAccount.NotFound","Trading Account was not Found"),HttpStatusCode.NotFound)
                    .ToActionResult();
            }
            //Active Trading Account ?
            //
            if (tradinAccount.TradingAccountType != Domain.Entities.Investors.TradingAccountType.Active)
            {
                return Wrappers.Result
                    .Failure(new Error("TradinAccount.NotActive", "حساب معاملاتی فعال نمی باشد"), HttpStatusCode.InternalServerError)
                    .ToActionResult();
            }

            return Wrappers.Result.Success().ToActionResult();

        }
    }
}
