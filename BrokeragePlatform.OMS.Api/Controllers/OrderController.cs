using Asp.Versioning;
using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Application.Dtos.Order;
using BrokeragePlatform.OMS.Application.Interfaces.ExternalServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BrokeragePlatform.OMS.Api.Wrappers;
using System.Reflection;
using BrokeragePlatform.OMS.Api.Extensions;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.OMS.Application.dto.orders;

namespace BrokeragePlatform.OMS.Api.Controllers;
[ApiController]
[ApiVersion(1)]
[Route("v{v:apiVersion}/api/[controller]")]
public class OrderController : ControllerBase
{
    private IInvestorApiClient _investorApiClient;
    private ISymbolApiClient _symbolApiClient;
    private IWalletApiClient _walletApiClient;
    private IOrderService _orderService;
    public OrderController(
        IInvestorApiClient investorApiClient,ISymbolApiClient symbolApiClient
        ,IWalletApiClient walletApiClient
        ,IOrderService orderService)
    {
        _investorApiClient = investorApiClient;
        _symbolApiClient = symbolApiClient;
        _walletApiClient = walletApiClient;
        _orderService = orderService;
    }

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
                {InvestorId =  dto.InvestorId
                ,TradingAccountId = dto.TradingAccountId
                ,SymbolId =  symbol.Id
                ,Side = dto.Side
                ,Quantity= dto.Quantity
                ,Price = dto.Price.Value
                ,Type =  dto.Type
                ,TimeInForce = dto.TimeInForce ?? TimeInForce.Day
                };
                 

        // Add Order : 

        var Result = await _orderService.Add(orderRequest);


        //IF Exception in Order We should be Cancle Reserve For User .  

        return Wrappers.Result.Create<Guid>(Result).ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _orderService.GetAllAsync();

        return Ok(orders);
    }
}
