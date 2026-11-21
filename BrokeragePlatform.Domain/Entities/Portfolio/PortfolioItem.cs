using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Domain.Exception.Portfolio;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Portfolio
{
    /// <summary>
    /// دارایی های داخل پرتفوی شامل شناسه نماد و تعداد دارایی و ...
    /// </summary>
    public class PortfolioItem
    {
        public Guid Id { get;private set; }

        public Guid PortfolioId { get;private set; }

        public Portfolio Portfolio { get; private set; }

        /// <summary>
        /// آی دی نماد
        /// </summary>
        public int SymbolId { get; set; }

        public decimal Quantity { get; set; }

        public DateTime CreateAt { get; set; }

        public Symbol Symbol { get; set; } = null!;

        protected PortfolioItem() { }

        internal PortfolioItem(Guid portfolioId , int symbolId , decimal quantity)
        {
            if (portfolioId == Guid.Empty)
                throw new PortfolioDomainException("شناسه پرتفو نمیتواند خالی باشد");
            if (symbolId <= 0)
                throw new ArgumentException("شناسه ی نماد نمیتواند کوچک از صفر باشد", nameof(symbolId));

            SetQuantity(quantity);
            

            SymbolId = symbolId;
            Id = Guid.NewGuid();
            PortfolioId = portfolioId;
            CreateAt = DateTime.Now;
           
        }

        internal void AddQuantity(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("مقدار افزایش سهم باید بزرگ تر از صفر باشد");

            Quantity += amount;
        }

        internal void DeductQuantity(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("مقدار کاهش سهم باید بزرگ تر از صفر باشد");

            if(Quantity - amount < 0)
                throw new InvalidOperationException("موجودی سهام کافی نیست");

            Quantity -= amount;
        }

        private void SetQuantity(decimal quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("تعداد اولیه دارایی نمیتواند منفی باشد");

            Quantity = quantity;
        }

    }
}
