using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Wallet
{
    public enum WalletStatus
    {
        Actvie = 1 , //کیف پول فعال است
        Blocked = 2 , //عملیات مالی مجاز نیست
        Closed = 3 , //کیف پول بسته شده است
    }
}
