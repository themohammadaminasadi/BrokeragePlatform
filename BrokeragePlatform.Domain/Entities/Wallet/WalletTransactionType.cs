using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Wallet
{
    public enum WalletTransactionType
    {
        Deposit =1, //واریز وجه
        Withdrawal = 2, //برداشت وجه
        Reserve = 3 , //رزرو پول برای معامله
        Release = 4 , //آزاد سازی پول مثلاً بعد از کسنل کردن معامله
        TradeSettlement = 5 , //انجام معامله
    }
}
