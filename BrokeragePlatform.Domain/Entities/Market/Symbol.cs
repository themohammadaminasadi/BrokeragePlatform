using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using BrokeragePlatform.Domain.Enums.Symbol;
using BrokeragePlatform.Domain.Exception.Market;

namespace BrokeragePlatform.Domain.Entities.Market
{
    /// <summary>
    /// مشخصات نماد
    /// </summary>
    public class Symbol
    {
        public int Id { get;private set; }

        public int MarketSimulatorSymbolId { get; private set; }


        public string Name { get;private set; }

        public string Code { get;private set; }

        public int MarketId { get; private set; }
        public Market Market { get; private set; }

        public SymbolStatus SymbolStatus { get;private set; }
        public string CompanyName { get;private set; }
        public long LastPrice { get; private set; }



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

        private Symbol(string code , string name , int marketId , SymbolStatus symbolStatus)
        {
            SetName(name);
            SetCode(code);

            if (marketId <= 0)
                throw new SymbolDomainException("شناسه بازار نامعتبر است.");

            MarketId = marketId;
            
            this.CreatAt = DateTime.Now;
        }

        private Symbol(string code, string name, int marketId, SymbolStatus symbolStatus,int marketSimulatorSymbolId, string companyName
            , long lastPrice)
        {
            SetName(name);
            SetCode(code);

            if (marketId <= 0)
                throw new SymbolDomainException("شناسه بازار نامعتبر است.");

            MarketId = marketId;
            MarketSimulatorSymbolId = marketSimulatorSymbolId;
            CompanyName = companyName;

            this.CreatAt = DateTime.Now;
            LastPrice = lastPrice;
        }


        //Update Price Symbol In BackGroundService

        public static Symbol Create(string name, string code, int marketId , SymbolStatus symbolStatus,
            int marketSimulatorSymbolId,string companyName,long lastPrice)
        {
            Symbol symbol = new Symbol(code,name, marketId, symbolStatus,marketSimulatorSymbolId,companyName,lastPrice);

            return symbol;
        }


        public static SymbolDetails CreateDetails(decimal toPrice , decimal fromPrice , Symbol symbol)
        {
            SymbolDetails details = new SymbolDetails();
            details.FromPrice = fromPrice;
            details.ToPrice = toPrice;
            details.Symbol = symbol;
            return details;
        }
       
        public void Active() => this.SymbolStatus = SymbolStatus.Actived;
        public void DeActvie () => this.SymbolStatus = SymbolStatus.DeActived;
        public void Stoped() => this.SymbolStatus = SymbolStatus.Stoped;

        public void AddPriceThreshold(decimal fromPrice , decimal toPrice)
        {
            if (fromPrice <= 0)
                throw new InvalidPriceThresholdException($"کمترین قیمت : {fromPrice} نمیتواند از صفر کوچک تر باشد");

            if (toPrice <= 0)
                throw new InvalidPriceThresholdException($"بیشترین قیمت : {toPrice} نمیتواند از صفر کوچک تر باشد");

            _symbolDetails.Add(new SymbolDetails
            {
                FromPrice = fromPrice,
                ToPrice = toPrice,
                Symbol = this
            });
        }
    }
}
