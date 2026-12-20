using BrokeragePlatform.Application.Interfaces.Wallet;
using BrokeragePlatform.Domain.Entities.Wallet;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Services
{
    public class WalletService : IWalletService
    {
        private readonly AppllicationDbContext _context;

        public WalletService(AppllicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasBalance(Guid investorId , decimal price)
        {
            return await _context.Wallets.AsNoTracking()
                .AnyAsync(x=>x.InvestorId == investorId && x.Balance >= price);
        }

        public async Task<bool> IsActive(Guid investorId)
        {
            return await _context.Wallets
                .AnyAsync(x=> x.InvestorId == investorId && x.Status == Domain.Entities.Wallet.WalletStatus.Actvie);   
        }


        public async Task<decimal> AvailableBalance(Guid investorId) 
        {
            var Wallet = await _context.Wallets.
                FirstOrDefaultAsync(x => x.InvestorId == investorId);
            
            return Wallet.AvailableBalance;
        }

        public async Task<Wallet> Get(Guid InvestorId)
        {
            return await _context.Wallets
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.InvestorId == InvestorId);
        }

        public async Task<decimal> UpdateReserveBalance(Guid investorId, long price)
        {
            var Wallet = await _context.Wallets
                .FirstOrDefaultAsync(x => x.InvestorId == investorId);

            if (Wallet == null)
            {
                return 0;
            }

            var NewReserveBalance = Wallet.UpdateReserve(price);

            await _context.SaveChangesAsync();

            return NewReserveBalance.ReserveBalance;

        }

        public async Task<Wallet> AllocationWalletToInvestor(Guid investorId)
        {
            var wallet = Wallet.AllocationWallet(investorId);

             _context.Wallets.Add(wallet);

            var Result = await _context.SaveChangesAsync();

            wallet = await _context.Wallets.FirstOrDefaultAsync(
                x => x.InvestorId == investorId);

            return wallet;

        }

        public async Task<bool> DepositToWallet(Guid investorId, long amount)
        {

            //Get Wallet 
            var wallet = await Get(investorId);

            if (wallet is null)
            {
                wallet =  await AllocationWalletToInvestor(investorId);
            }

            wallet.RegisterTransaction(
                amount, WalletTransactionType.Deposit);


            return true;



        }

        public async Task<bool> Withdrawal(Guid investorId, long amount)
        {
            var wallet = await Get(investorId);

            if (wallet is null)
            {
                wallet = await AllocationWalletToInvestor(investorId);
            }

            wallet.RegisterTransaction(
                amount, WalletTransactionType.Withdrawal);
            return true;
        }

        public Task<decimal> UpdateReserveBalance(Guid investorId, decimal price)
        {
            throw new NotImplementedException();
        }
    }
}
