using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Portfolio
{
    /// <summary>
    /// پرتفوی متعلق به سرمایه گذاری شامل شناسه سرمایه گذار و تاریخ ایجاد و ...
    /// </summary>
    public class Portfolio
    {
        public Guid Id { get;private set; }

        public DateTime CreatedAt { get; private set; } = DateTime.Now;

        public Guid InvestorId { get; private set; }

        public Investor Investor { get; private set; }

        private readonly List<PortfolioItem> _portfolioItem = new();

        public IReadOnlyCollection<PortfolioItem> portfolioItems => _portfolioItem.AsReadOnly();



        protected Portfolio() { }

        public Portfolio(Guid investorId)
        {
            SetInvestorId(investorId);

            InvestorId = investorId;
        }
        private void SetInvestorId(Guid investorId)
        {
            if (investorId == Guid.Empty)
                throw new Exception("شناسه سرمایه گذار نمیتواند خالی باشد");

            InvestorId = investorId;
        }
        public Portfolio Create(Guid investorId)
        {
            SetInvestorId(investorId);
            InvestorId = investorId;
            Id = Guid.NewGuid();
            return this;
        }

        /// <summary>
        /// خرید سهم یا افزایش سهم
        /// </summary>
        /// <param name="symbolId"></param>
        /// <param name="quantity"></param>
        public void BuyAsset(int symbolId,decimal quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("تعداد سهم خریداری شده باید بزرگتر از صفر باشد.");


            var ExistingItem = _portfolioItem.FirstOrDefault(x=>x.SymbolId == symbolId);

            if (ExistingItem != null)
            {
                ExistingItem.AddQuantity(quantity);
            }

            else
            {
                var NewItem = new PortfolioItem(this.Id, symbolId, quantity);
                _portfolioItem.Add(NewItem);
            }
        }
        /// <summary>
        /// فروش سهام
        /// </summary>
        /// <param name="symbolId"></param>
        /// <param name="quantity"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void SellAsset(int symbolId, decimal quantity)
        {
            if (symbolId <= 0)
                throw new ArgumentException("شناسه نماد نمیتواند کوچک تر از صفر باشد");

            var ExistingItem = _portfolioItem.FirstOrDefault(x => x.SymbolId == symbolId);

            if (ExistingItem == null)
            {
                throw new InvalidOperationException("این نماد در پرتفوی شما وجود ندارد.");
            }

            ExistingItem.DeductQuantity(quantity);
        }

    }
}
