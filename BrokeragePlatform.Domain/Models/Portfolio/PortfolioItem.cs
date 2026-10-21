using BrokeragePlatform.Domain.Models.Market;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Portfolio
{
    /// <summary>
    /// دارایی های داخل پرتفوی شامل شناسه نماد و تعداد دارایی و ...
    /// </summary>
    public class PortfolioItem
    {
        public Guid Id { get; set; }

        public Guid PortfolioId { get; set; }

        public Portfolio Portfolio { get; set; }

        /// <summary>
        /// آی دی نماد
        /// </summary>
        public int SymbolId { get; set; }

        public decimal Quantity { get; set; }

        public DateTime CreateAt { get; set; }

        public Symbol Symbol { get; set; } = null!;

    }
}
