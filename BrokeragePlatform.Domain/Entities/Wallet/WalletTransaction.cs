using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Wallet
{
    /// <summary>
    /// سابقه عملیات مالی کیف پول، مثل واریز، برداشت و ثبت ناشی از معامله
    /// </summary>
    public class WalletTransaction
    {
        public Guid Id { get;private set; }
        public Guid WalletId { get;private set; }

        public WalletTransactionType Type { get; set; }

        public DateTime CreatedAt { get; set; }

        public Wallet Wallet { get; set; } = null!;

        /// <summary>
        /// مبلغ عملیات مالی چه قدر بوده است؟
        /// </summary>
        public decimal Amount { get;private set; }

        /// <summary>
        /// موجودی کل پس از عملیات
        /// </summary>
        public decimal BalanceAfter { get;private set; }
        /// <summary>
        /// بعد از این عملیات، چه مبلغی رزرو بود؟
        /// </summary>
        public decimal ReservedBalanceAfter { get;private set; }

        public WalletTransaction(Guid walletId, decimal amount, WalletTransactionType type
            ,decimal balanceAfter,decimal reservedBalanceAfter)
        {
            if (amount <= 0)
                throw new ArgumentException("مبلغ تراکنش باید بزرگتر از صفر باشد.", nameof(amount));

            Id = Guid.NewGuid();
            WalletId = walletId;
            Amount = amount;
            Type = type;
            CreatedAt = DateTime.UtcNow;
            BalanceAfter = balanceAfter;
            ReservedBalanceAfter = reservedBalanceAfter;
        }
    }
}
