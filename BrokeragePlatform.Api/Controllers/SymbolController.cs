using Asp.Versioning;
using BrokeragePlatform.Api.Dtos;
using BrokeragePlatform.Api.Extensions;
using BrokeragePlatform.Api.ViewModels.Market;
using BrokeragePlatform.Api.Wrappers;
using BrokeragePlatform.Application.Interfaces.Symbol;
using BrokeragePlatform.Application.Interfaces.Wallet;
using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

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
            var symbol = Symbol.Create(model.Name, model.Code, model.MarketId, model.SymbolStatus,model.MarketSimulatorSymbolId,model.CompanyName,model.lastPrice);

            var Result = await _symbolService.Add(symbol);

            return Ok(Result);
        }


        public async Task<IActionResult> SymbolEligibility(CheckSymbolEligibilityRequest dto)
        {
            var ExsistSymbol = await _symbolService.ExistsSymbol(dto.Code);

            if (!ExsistSymbol)
                return Wrappers.Result
                .Failure<bool>(Error.SymbolNotFound, HttpStatusCode.NotFound)
                .ToActionResult();


            var ActiveSymbol = await _symbolService.IsActive(dto.Code);

            if (!ActiveSymbol)
                return Wrappers.Result
                    .Failure<bool>(Error.SymbolNotActive, HttpStatusCode.BadRequest)
                    .ToActionResult();

            //var ActiveWallet = await _walletService.IsActive(model.InvestorId);

            ////Wallet Is Active ? 
            //if (!ActiveWallet)
            //    return Wrappers.Result
            //        .Failure<bool>(Error.WalletNotActive, HttpStatusCode.BadRequest)
            //        .ToActionResult();

            //Is this Price Between From Price And ToPrice ? 

            var ExistsSymbolPrice = await _symbolService.IsRangePrice(dto.Price, dto.Code);

            if (!ExistsSymbolPrice)
                return Wrappers.Result
                    .Failure<bool>(Error.SymbolNotBetweenRange, HttpStatusCode.BadRequest)
                    .ToActionResult();


            return Wrappers.Result.Success().ToActionResult();
        }



            


        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var symbol = await _symbolService.GetAsync(id);

            return Ok(symbol);
        }

        [HttpGet]
        public async Task<IActionResult> GetWithCode(string code)
        {
            var symbol = await _symbolService.GetAsync(code);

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
