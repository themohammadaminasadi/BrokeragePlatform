using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Transactions;

namespace BrokeragePlatform.Domain.Entities.Wallet
{
    /// <summary>
    /// وضعیت مالی کیف پول، شامل موجودی و رزرو شده
    /// </summary>
    public class Wallet
    {
        private readonly List<WalletTransaction> _transactions = new();
        public Guid Id { get;private set; }

        public Guid InvestorId { get;private set; }
        public Investor Investor { get; set; } = null!;
        /// <summary>
        /// موجودی کل
        /// </summary>
        public decimal Balance { get;private set; }

        /// <summary>
        /// موجودی رزرو شده
        /// </summary>
        public decimal ReserveBalance { get;private set; }

        /// <summary>
        /// موجودی قابل استفاده - محاسباتی هست
        /// </summary>
        public decimal AvailableBalance => Balance - ReserveBalance;

        public Currency Currency { get; private set; }

        public WalletStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }


        public IReadOnlyCollection<WalletTransaction> Transactions
            => _transactions.AsReadOnly();

        protected Wallet(){ }

        public static Wallet UpdateReserve( decimal reserveBalance)
        {
            var Wallet = new Wallet();  
            Wallet.ReserveBalance += reserveBalance;
            return Wallet;

        }

        public void RegisterTransaction(decimal amount,WalletTransactionType type,
            string description = "") 
        {
            if (type == WalletTransactionType.Withdrawal && AvailableBalance < amount) 
            {
                throw new DomainException("موجودی کافی برای برداشت وجود ندارد");
            }

            switch (type) //چه طوری عملیاتی انجام شده است ؟
            {
                case WalletTransactionType.Deposit:
                    Balance += amount;
                    break;
                case WalletTransactionType.Withdrawal: 
                    Balance -= amount;
                    break;
                case WalletTransactionType.Reserve:
                    ReserveBalance += amount;
                    break;
                case WalletTransactionType.Release:
                    if (amount > ReserveBalance)
                    {
                        throw new DomainException("مبلغ آزاد سازی بیشتر از مبلغ رزوز شده است و قابل قبول نیست");
                    }
                    ReserveBalance -= amount;
                    break;
                case WalletTransactionType.TradeSettlement:
                    if (amount > ReserveBalance)
                        throw new InvalidOperationException("مبلغ تسویه نمی‌تواند بیشتر از مبلغ رزرو شده باشد.");
                    ReserveBalance -= amount;
                    Balance -= amount;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), $"نوع تراکنش {type} تعریف نشده است.");

            }

            var Transaction = new WalletTransaction(this.Id,amount,type,Balance,
                ReserveBalance);


            _transactions.Add(Transaction);

        }
    }
}
