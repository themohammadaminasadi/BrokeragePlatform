using Asp.Versioning;
using BrokeragePlatform.Api.Extensions;
using BrokeragePlatform.Api.ViewModels.Order;
using BrokeragePlatform.Api.Wrappers;
using BrokeragePlatform.Application;
using BrokeragePlatform.Application.Dtos.Order;
using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Application.Interfaces.Order;
using BrokeragePlatform.Application.Interfaces.Symbol;
using BrokeragePlatform.Application.Interfaces.Wallet;
using BrokeragePlatform.Domain.Entities.Portfolio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.Api.Controllers
{

    
    [ApiController]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    [ApiVersion(1)]
    public class OrderController : ControllerBase
    {
        private IOrderService _orderService;
        private IInvestorService _investorService;
        private ISymbolService _symbolService;
        private IWalletService _walletService;
        private IPortfolioService _portfolioService;
        public OrderController(IOrderService orderService
            ,IInvestorService investorService
            ,ISymbolService symbolService
            ,IWalletService walletService
            ,IPortfolioService portfolioService)
        {
            _orderService = orderService;
            _investorService = investorService;
            _symbolService = symbolService;
            _walletService = walletService;
            _portfolioService = portfolioService;
        }

        [HttpPost]
        [Obsolete("ثبت سفارش از طریق آدرس زیر انجام نمیشود.")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status410Gone)]
        public async Task<IActionResult> Add(BrokeragePlatform.Api.ViewModels.Order.AddOrderRequest model)
        {
            //var ExistsInvestor = await _investorService.ExistsInvestor(model.InvestorId);
            //if (!ExistsInvestor)
            //    return Wrappers.Result.
            //        Failure<bool>(Error.InvestorNotFound, HttpStatusCode.NotFound)
            //        .ToActionResult();



            //var ActiveInvestor = await _investorService.IsActive(model.InvestorId);
            //if(!ActiveInvestor)
            //    return Wrappers.Result
            //        .Failure<bool>(Error.InevstorNotActive,HttpStatusCode.BadRequest)
            //        .ToActionResult();

            //var ExsistSymbol = await _symbolService.ExistsSymbol(model.SymbolId);

            //if(!ExsistSymbol)
            //    return Wrappers.Result
            //    .Failure<bool>(Error.SymbolNotFound, HttpStatusCode.NotFound)
            //    .ToActionResult();


            //var ActiveSymbol = await _symbolService.IsActive(model.SymbolId);

            //if (!ActiveSymbol)
            //    return Wrappers.Result
            //        .Failure<bool>(Error.SymbolNotActive, HttpStatusCode.BadRequest)
            //        .ToActionResult();

            //var ActiveWallet = await _walletService.IsActive(model.InvestorId);

            ////Wallet Is Active ? 
            //if (!ActiveWallet)
            //    return Wrappers.Result
            //        .Failure<bool>(Error.WalletNotActive, HttpStatusCode.BadRequest)
            //        .ToActionResult();

            //Is this Price Between From Price And ToPrice ? 

            //var ExistsSymbolPrice = await _symbolService.IsRangePrice(model.Price, model.SymbolId);

            ////if (!ExistsSymbolPrice)
            ////    return Wrappers.Result
            ////        .Failure<bool>(Error.SymbolNotBetweenRange, HttpStatusCode.BadRequest)
            ////        .ToActionResult();

            //// Symbol : Quantity * Price 
            //var orderPrice = model.Quantity * model.Price;

            //var HasBalance = await _walletService.HasBalance(model.InvestorId, orderPrice);

            //if (!HasBalance)
            //    return BadRequest();

            //var availableBalance = await _walletService.AvailableBalance(model.InvestorId);

            //if (availableBalance < orderPrice)
            //{
            //    return BadRequest();
            //}


            //var WalletInvestor = await _walletService.Get(model.InvestorId);

            ////Reserve Balance : 
            //var NewReserve = await _walletService.UpdateReserveBalance(model.InvestorId, orderPrice);


            //if (NewReserve <= 0)
            //{
            //    return BadRequest();
            //}

            ////Add Wallet Transaction : 
            //WalletInvestor.RegisterTransaction(orderPrice, Domain.Entities.Wallet.WalletTransactionType.Reserve);


            ////Add Order 
            //Application.Dtos.Order.AddOrderRequest orderRequest =
            //    new Application.Dtos.Order.AddOrderRequest
            //    {
            //        InvestorId = model.InvestorId,
            //        Side = model.Side,
            //        Status = model.Status,
            //        SymbolId = model.SymbolId,
            //        Price = orderPrice,
            //        Quantity = model.Quantity,
            //    };

            //var Result = await _orderService.Add(orderRequest);

            ////Add 
            //if (Result == Guid.Empty)
            //{
            //    return BadRequest();
            //}

            //var Portfolio = await _portfolioService.GetByInvestorIdAsync(orderRequest.InvestorId);

            //if (Portfolio is null)
            //{
            //    Portfolio createPortfolio = new Portfolio(orderRequest.InvestorId);
            //    createPortfolio.Create(orderRequest.InvestorId);
            //}

            //Portfolio.BuyAsset(orderRequest.SymbolId, orderRequest.Quantity);


            //return Wrappers.Result.Create<Guid>(Result).ToActionResult(); 

            return Problem(
                   statusCode: StatusCodes.Status410Gone,
                   title: "مسیر ثبت سفارش از investor غیر فعال شده است",
                   detail: "خواهشمند است طی درخواست رسمی جهت تهیه آدرس جدید اقدام فرمایید."
                   );
        }
    }
}
