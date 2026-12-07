using BrokeragePlatform.MarketSimulator.Domain.Enums.Symbol;
using BrokeragePlatform.MarketSimulator.Domain.Exception.Market;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Text;


namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    /// <summary>
    /// مشخصات نماد
    /// </summary>
    public class Symbol
    {
        public int Id { get;private set; }

        public string Name { get;private set; }

        public string Code { get;private set; }
        public long LastPrice { get; private set; }
        public int MarketId { get; private set; }
        public Market Market { get; private set; }

        public string SymbolCompanyName { get; set; }

        //public SymbolStatus SymbolStatus { get;private set; }
        public string Status { get; set; }

        public DateTime CreatAt { get; private set; }

        private readonly List<SymbolDetails> _symbolDetails = new();

        public IReadOnlyCollection<SymbolDetails> SymbolDetails => _symbolDetails.AsReadOnly();

        protected Symbol() { }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new SymbolDomainException("نام نماد نمیتواند خالی باشد");
            }
            Name = name.Trim();
        }
        public void SetCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new SymbolDomainException("کد نماد نمیتواند خالی باشد");
            }
            Code = code.Trim();
        }

        private Symbol(string code , string name , int marketId,string status,long lastPrice,string companyName)
        {
            SetName(name);
            SetCode(code);

            if (marketId <= 0)
                throw new SymbolDomainException("شناسه بازار نامعتبر است.");

            MarketId = marketId;
            Status = status;
            LastPrice = LastPrice;
            this.CreatAt = DateTime.Now;
            SymbolCompanyName = companyName;
        }

        //Update Price Symbol In BackGroundService

        public static Symbol Create(string code, string name, int marketId, string status,
            string companyName,long lastPrice)
        {
            Symbol symbol = new Symbol(code,name, marketId, status,lastPrice,companyName);

            return symbol;
        }


        public static SymbolDetails CreateDetails(long toPrice , long fromPrice ,int symbolId)
        {
            SymbolDetails details = new SymbolDetails(fromPrice,toPrice,true,symbolId);
            return details;
        }
       
        //public void Active() => this.SymbolStatus = SymbolStatus.Actived;
        //public void DeActvie () => this.SymbolStatus = SymbolStatus.DeActived;
        //public void Stoped() => this.SymbolStatus = SymbolStatus.Stoped;

        public void AddPriceThreshold(long fromPrice , long toPrice)
        {
            if (fromPrice <= 0)
                throw new InvalidPriceThresholdException($"کمترین قیمت : {fromPrice} نمیتواند از صفر کوچک تر باشد");

            if (toPrice <= 0)
                throw new InvalidPriceThresholdException($"بیشترین قیمت : {toPrice} نمیتواند از صفر کوچک تر باشد");

            _symbolDetails.Add(new SymbolDetails(fromPrice,toPrice,true,Id));
        }

        public void UpdatePrice(long newPrice)
        {
            var activeThreshold = _symbolDetails
                .FirstOrDefault(x => x.IsActive);

            if (activeThreshold is null)
                throw new InvalidPriceThresholdException(
                    "برای این نماد محدوده قیمت فعالی تعریف نشده است.");

            if (newPrice < activeThreshold.FromPrice ||
                newPrice > activeThreshold.ToPrice)
            {
                throw new InvalidPriceThresholdException(
                    "قیمت جدید خارج از محدوده مجاز است.");
            }

            LastPrice = newPrice;
        }
    }
}
