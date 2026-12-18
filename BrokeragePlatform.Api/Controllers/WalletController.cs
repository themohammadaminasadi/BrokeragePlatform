using BrokeragePlatform.Api.Dtos;
using BrokeragePlatform.Api.Extensions;
using BrokeragePlatform.Api.Wrappers;
using BrokeragePlatform.Application.Interfaces.Wallet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BrokeragePlatform.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;
        

        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet]
        public async Task<IActionResult> WalletEgilibility(CheckWalletForRegisterOrderRequest dto)
        {

            var ActiveWallet = await _walletService.IsActive(dto.InvestorId);

            //Wallet Is Active ? 
            if (!ActiveWallet)
                return Wrappers.Result
                    .Failure<bool>(Error.WalletNotActive, HttpStatusCode.BadRequest)
                    .ToActionResult();

            return Wrappers.Result.Success().ToActionResult();


        }

        [HttpPost]
        public async Task<IActionResult> Withdrawal([FromBody] Guid investorId,long amount)
        {
            var result = await _walletService.Withdrawal(investorId, amount);
            return result
            ? Result.Success(true).ToActionResult()
            : Result.Failure<bool>(
                new Error("Wallet.WithdrawalRejected", "Withdrawal was rejected."),
                HttpStatusCode.Conflict).ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> Deposit([FromBody] Guid investorId, long amount)
        {
            var result = await _walletService.DepositToWallet(investorId, amount);

            return result
            ? Result.Success(true).ToActionResult()
            : Result.Failure<bool>(
                new Error("Wallet.WithdrawalRejected", "Withdrawal was rejected."),
                HttpStatusCode.Conflict).ToActionResult();
        }

        //public async Task<IActionResult> Reserve(ReserveWalletRequest dto)
        //{
        //    var HasBalance = await _walletService.HasBalance(dto.InvestorId, dto.OrderPrice);

        //    if (!HasBalance)
        //        return Wrappers.Result
        //            .Failure<bool>(new Error("Wallet.HasNotBalance", "موجودی کیف پول شما کافی نمی باشد")
        //            , HttpStatusCode.BadRequest)
        //            .ToActionResult();


        //    var availableBalance = await _walletService.AvailableBalance(dto.InvestorId);

        //    if (availableBalance < dto.OrderPrice)
        //    {
        //        return Wrappers.Result
        //            .Failure<bool>(new Error("Wallet.HasNotBalance", "موجودی کیف پول شما کافی نمی باشد")
        //            , HttpStatusCode.BadRequest)
        //            .ToActionResult();

        //    }


        //    var WalletInvestor = await _walletService.Get(dto.InvestorId);

        //    //Reserve Balance : 
        //    var NewReserve = await _walletService.UpdateReserveBalance(dto.InvestorId, dto.OrderPrice);


        //    if (NewReserve <= 0)
        //    {
        //        return BadRequest();
        //    }

        //    //Add Wallet Transaction : 
        //    WalletInvestor.RegisterTransaction(dto.OrderPrice, Domain.Entities.Wallet.WalletTransactionType.Reserve);


        //    //Response : 


        //}
    }
}
