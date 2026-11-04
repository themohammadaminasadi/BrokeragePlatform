using BrokeragePlatform.Domain.Entities.Investors;
using System;
using System.Collections.Generic;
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
        

    }
}
