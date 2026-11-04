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
    }
}
