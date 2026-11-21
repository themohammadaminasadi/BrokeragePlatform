using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Investors;

public class TradingAccount
{
    public Guid Id { get; set; }

    public Investor Investor { get; set; }

    public DateTime CreateAt { get; set; }

    public string AccountNumber { get; set; }

    public TradingAccountType TradingAccountType { get; set; }
}