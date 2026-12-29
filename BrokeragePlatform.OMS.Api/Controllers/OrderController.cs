using Asp.Versioning;
using BrokeragePlatform.OMS.Api.Extensions;
using BrokeragePlatform.SharedPresentation.Wrappers;
using BrokeragePlatform.OMS.Application.dto.orders;
using BrokeragePlatform.OMS.Application.Dtos.Order;
using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using BrokeragePlatform.OMS.Application.UseCases.Order.Commands.Add;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenTelemetry.Trace;
using System.Net;
using System.Reflection;
using System.Threading;
using BrokeragePlatform.OMS.Application.UseCases.Order.Queris.GetWithInvestorId;

namespace BrokeragePlatform.OMS.Api.Controllers;
[ApiController]
[ApiVersion(1)]
[Route("v{v:apiVersion}/api/[controller]")]
public class OrderController : ControllerBase
{
    private IInvestorApiClient _investorApiClient;
    private ISymbolApiClient _symbolApiClient;
    private IWalletApiClient _walletApiClient;
    private readonly IProfileApiClient _profileApiClient;
    private IOrderService _orderService;
    private ISender _sender;
    public OrderController(
        IInvestorApiClient investorApiClient, ISymbolApiClient symbolApiClient
        , IWalletApiClient walletApiClient
        , IProfileApiClient profileApiClient
        , IOrderService orderService
        , ISender sender)
    {
        _investorApiClient = investorApiClient;
        _symbolApiClient = symbolApiClient;
        _walletApiClient = walletApiClient;
        _profileApiClient = profileApiClient;
        _orderService = orderService;
        _sender = sender;
    }


    //Cancle Order 
    //Check Submit By Order 
    //Joda kardan dokme Buy and Sell 


    [ApiVersion(1)]
    [Obsolete("این متد از دسترس  خارج شده است")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status410Gone)]
    [HttpPost]
    public async Task<IActionResult> AddOrder(RegisterOrderRequest dto)
    {
        //Amin Must To Do Add Parameter AccountType In Investor Service and Controller Check investor for register order

        //Exsist Investor ? 
        //Actvie Investor ? 
        //Active Tranding Account ? 
        //This Checking is Eligibility Investor : 
        var checkInvestor = await _investorApiClient.CheckOrderEligibilityAsync(dto.InvestorId, dto.TradingAccountId);

        if (!checkInvestor)
            return BadRequest("سرمایه‌گذار یا حساب معاملاتی مجاز به ثبت سفارش نیست.");


        //Exsist Symbol ? 

        var checkSymbol = await _symbolApiClient.CheckSymbolEligibility(dto.Price.Value, dto.SymbolCode);

        if (!checkSymbol)
            return BadRequest("پردازش نماد با مشکل رو به رو شده است.");


        //Get Info Symbol 

        var symbol = await _symbolApiClient.GetWithCode(dto.SymbolCode);

        if (symbol == null)
            return BadRequest("نماد وجود ندارد");


        var orderPrice = dto.Price * dto.Quantity;

        //Send Order Price To Investor For Checking Wallet 

        var checkWallet = await _walletApiClient.WalletEgilibility(dto.InvestorId);

        if (!checkWallet)
            return BadRequest("پردازش اولیه کیف پول شما به مشکل خورده است");

        //IF Order Was Buy 
        var reserve = await _walletApiClient.Reserve(orderPrice.Value, dto.InvestorId);

        //IF Order Was Sell , We Should Rerserve Quantity From Portfolio

        if (!checkWallet)
            return BadRequest("امکان رزور اولیه از کیف پول شما وچود ندارد");

        long Price = 0;

        if (dto.Type == OrderType.Limit && dto.Price is not null)
        {
            Price = dto.Price.Value;
        }

        Application.Dtos.AddOrderRequest orderRequest =
                new Application.Dtos.AddOrderRequest
                { InvestorId = dto.InvestorId
                , TradingAccountId = dto.TradingAccountId
                , SymbolId = symbol.Id
                , Side = dto.Side
                , Quantity = dto.Quantity
                , Price = dto.Price.Value
                , Type = dto.Type
                , TimeInForce = dto.TimeInForce ?? TimeInForce.Day
                };


        // Add Order : 

        //var Result = await _orderService.Add(orderRequest);


        //IF Exception in Order We should be Cancle Reserve For User .  

        //return Wrappers.Result.Create<Guid>(Result).ToActionResult();

        return Problem(
            statusCode: StatusCodes.Status410Gone,
            title: "متد مد نظر دیگر در دسترس نخواهد بود",
            detail: "خواهشمند است از متد Add برای ثبت سفارش استفاده کنید"
            );
    }


    [ApiVersion(2)]
    [HttpPost]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status410Gone)]
    public async Task<IActionResult> Add(RegisterOrderRequest dto)
    {
        //Amin Must To Do Add Parameter AccountType In Investor Service and Controller Check investor for register order

        //Exsist Investor ? 
        //Actvie Investor ? 
        //Active Tranding Account ? 
        //This Checking is Eligibility Investor : 
        var checkInvestor = await _investorApiClient.CheckOrderEligibilityAsync(dto.InvestorId, dto.TradingAccountId);

        if (!checkInvestor)
            return BadRequest("سرمایه‌گذار یا حساب معاملاتی مجاز به ثبت سفارش نیست.");


        //Exsist Symbol ? 

        var checkSymbol = await _symbolApiClient.CheckSymbolEligibility(dto.Price.Value, dto.SymbolCode);

        if (!checkSymbol)
            return BadRequest("پردازش نماد با مشکل رو به رو شده است.");


        //Get Info Symbol 

        var symbol = await _symbolApiClient.GetWithCode(dto.SymbolCode);

        if (symbol == null)
            return BadRequest("نماد وجود ندارد");


        var orderPrice = dto.Price * dto.Quantity;

        //Send Order Price To Investor For Checking Wallet 

        var checkWallet = await _walletApiClient.WalletEgilibility(dto.InvestorId);

        if (!checkWallet)
            return BadRequest("پردازش اولیه کیف پول شما به مشکل خورده است");

        //IF Order Was Buy 
        var reserve = await _walletApiClient.Reserve(orderPrice.Value, dto.InvestorId);

        //IF Order Was Sell , We Should Rerserve Quantity From Portfolio

        if (!checkWallet)
            return BadRequest("امکان رزور اولیه از کیف پول شما وچود ندارد");

        long Price = 0;

        if (dto.Type == OrderType.Limit && dto.Price is not null)
        {
            Price = dto.Price.Value;
        }

        Application.Dtos.AddOrderRequest orderRequest =
                new Application.Dtos.AddOrderRequest
                {
                    InvestorId = dto.InvestorId
                ,
                    TradingAccountId = dto.TradingAccountId
                ,
                    SymbolId = symbol.Id
                ,
                    Side = dto.Side
                ,
                    Quantity = dto.Quantity
                ,
                    Price = dto.Price.Value
                ,
                    Type = dto.Type
                ,
                    TimeInForce = dto.TimeInForce ?? TimeInForce.Day
                };


        // Add Order : 

        //var Result = await _orderService.Add(orderRequest);


        //IF Exception in Order We should be Cancle Reserve For User .  

        return Problem(
            statusCode: StatusCodes.Status410Gone,
            title: "متد مد نظر دیگر در دسترس نخواهد بود",
            detail: "خواهشمند است از متد Add برای ثبت سفارش استفاده کنید"
            );

    }


    [ApiVersion(3)]
    [HttpPost]
    public async Task<IActionResult> Add(RegisterOrderRequest dto, CancellationToken cancellationToken)
    {
        //Amin Must To Do Add Parameter AccountType In Investor Service and Controller Check investor for register order

        //Exsist Investor ? 
        //Actvie Investor ? 
        //Active Tranding Account ? 
        //This Checking is Eligibility Investor : 
        var checkInvestor = await _investorApiClient.CheckOrderEligibilityAsync(dto.InvestorId, dto.TradingAccountId);

        if (!checkInvestor)
            return BadRequest("سرمایه‌گذار یا حساب معاملاتی مجاز به ثبت سفارش نیست.");


        //Exsist Symbol ? 

       


        //Get Info Symbol 

        var symbol = await _symbolApiClient.GetWithCode(dto.SymbolCode);

        if (symbol == null)
            return BadRequest("نماد وجود ندارد");


        long Price = 0;

        // قیمت را خود بازار انتخاب کند
        if (dto.Type == OrderType.Market)
        {
            Price = 0;
        }

        // قیمت را خود کاربر وارد کرده است
        if (dto.Type == OrderType.Limit)
        {
            if (dto.Price is not null || dto.Price <= 0)
            {
                return BadRequest("قیمت سفارش نامعتبر است.");
            }

            var checkSymbol = await _symbolApiClient.CheckSymbolEligibility(dto.Price.Value, dto.SymbolCode);

            if (!checkSymbol)
                return BadRequest("پردازش نماد با مشکل رو به رو شده است.");

            Price = dto.Price.Value;

        }


        var orderPrice = dto.Price * dto.Quantity;

        //Send Order Price To Investor For Checking Wallet 

        //CHECK SIDE ORDER : 

        if (dto.Side == OrderSide.Buy)
        {
            var checkWallet = await _walletApiClient.WalletEgilibility(dto.InvestorId);

            if (!checkWallet)
                return BadRequest("پردازش اولیه کیف پول شما به مشکل خورده است");


            //IF Order Was Buy
            var reserve = await _walletApiClient.Reserve(orderPrice.Value, dto.InvestorId);

            //IF Order Was Sell , We Should Rerserve Quantity From Portfolio

            if (!checkWallet)
                return BadRequest("امکان رزور اولیه از کیف پول شما وچود ندارد");




        }

        if (dto.Side == OrderSide.Sell)
        {
            //Reserve Quantity From Portfolio :

            var reserveQuantity = await _profileApiClient.ReserveQuantity(dto.InvestorId, symbol.Id, dto.Quantity);

            if (!reserveQuantity)
                return BadRequest("امکان رزرو اولیه از پرتفوی شما وجود ندارد");

            
        }



        //IF Order Was Buy 


      

        AddOrderCommand orderRequest =
                new AddOrderCommand
                {
                    InvestorId = dto.InvestorId
                ,
                    TradingAccountId = dto.TradingAccountId
                ,
                    SymbolId = symbol.Id
                ,
                    Side = dto.Side
                ,
                    Quantity = dto.Quantity
                ,
                    Price = dto.Price.Value
                ,
                    Type = dto.Type
                ,
                    TimeInForce = dto.TimeInForce ?? TimeInForce.Day
                };


        // Add Order : 

        var result = await _sender.Send(orderRequest, cancellationToken);



        //IF Exception in Order We should be Cancle Reserve For User .  

        return result.ToActionResult();

    }
    
    
    
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _orderService.GetAllAsync();

        return Ok(orders);
    }

    [HttpGet($"GetOrder")]
    public async Task<IActionResult> Get(GetWithInvestorIdQuery query)
    {
        var result = _sender.Send(query);
        return Ok(result);
    }
}
