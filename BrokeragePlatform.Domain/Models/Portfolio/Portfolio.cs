using BrokeragePlatform.Domain.Models.Investors;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Portfolio
{
    /// <summary>
    /// پرتفوی متعلق به سرمایه گذاری شامل شناسه سرمایه گذار و تاریخ ایجاد و ...
    /// </summary>
    public class Portfolio
    {
        public Guid Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public Guid InvestorId { get; set; }

        public Investor Investor { get; set; }

    }
}
