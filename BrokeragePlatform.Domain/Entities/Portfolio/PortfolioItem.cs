using BrokeragePlatform.Domain.Entities.Market;
using BrokeragePlatform.Domain.Exception.Portfolio;
using BrokeragePlatform.SharedDomain.Entities;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Portfolio
{
    /// <summary>
    /// دارایی های داخل پرتفوی شامل شناسه نماد و تعداد دارایی و ...
    /// </summary>
    public class PortfolioItem : IEntity, IUpdatableEntity
    {
        public Guid Id { get;private set; }

        public Guid PortfolioId { get;private set; }

        public Portfolio Portfolio { get; private set; }

        /// <summary>
        /// آی دی نماد
        /// </summary>
        public int SymbolId { get; set; }

        public long Quantity { get; set; }

        /// <summary>
        /// سهام رزرو شده برای سفارش های فروش
        /// </summary>
        public long ReservedQuantity { get; set; }

        /// <summary>
        ///  سهام قابل فروش
        /// </summary>
        public long AvailableQuantity => Quantity - ReservedQuantity;

        public Symbol Symbol { get; set; } = null!;
        public DateTime CreatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public DateTime? UpdatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Guid UpdatedByUserId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        protected PortfolioItem() { }

        internal PortfolioItem(Guid portfolioId , int symbolId , long quantity)
        {
            if (portfolioId == Guid.Empty)
                throw new PortfolioDomainException("شناسه پرتفو نمیتواند خالی باشد");

            if (symbolId <= 0)
                throw new ArgumentException("شناسه ی نماد نمیتواند کوچک از صفر باشد", nameof(symbolId));

            SetQuantity(quantity);
            

            SymbolId = symbolId;
            Id = Guid.NewGuid();
            PortfolioId = portfolioId;
            CreatedAt = DateTime.Now;
           
        }

        internal void ReserveQuantity(long amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("مقدار رزرو سهم باید بزرگ تر از صفر باشد");
            
            if (AvailableQuantity - amount < 0)
                throw new InvalidOperationException("موجودی سهام کافی نیست");
            
            ReservedQuantity += amount;
            UpdatedAt = DateTime.Now;
            //Refactor And Create User Class For Admin 
            UpdatedByUserId = Portfolio.InvestorId;
        }

        internal void AddQuantity(long amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("مقدار افزایش سهم باید بزرگ تر از صفر باشد");

            Quantity += amount;
            UpdatedAt = DateTime.Now;
            //Refactor And Create User Class For Admin 
            UpdatedByUserId = Portfolio.InvestorId;
        }

        internal void DeductQuantity(long amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("مقدار کاهش سهم باید بزرگ تر از صفر باشد");

            if(Quantity - amount < 0)
                throw new InvalidOperationException("موجودی سهام کافی نیست");

            Quantity -= amount;
            UpdatedAt = DateTime.Now;
            //Refactor And Create User Class For Admin 
            UpdatedByUserId = Portfolio.InvestorId;
        }

        private void SetQuantity(long quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("تعداد اولیه دارایی نمیتواند منفی باشد");

            Quantity = quantity;
        }

    }
}
