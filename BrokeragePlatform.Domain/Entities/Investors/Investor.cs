using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Investors
{
    public class Investor
    {
        public Guid Id { get;private set; }
        public bool IsActive { get;private set; }
        public InvestorType InvestorType { get;private set; }

        public DateTime CreatedAt { get;private set; }

        //public IndividualInvestor? individualProfile { get;private set;}

        //public LegalInvestor? LegalProfile { get;private set; }

        protected Investor()
        {
            this.Id = Guid.NewGuid();   
            CreatedAt = DateTime.Now;
        }

        public static Investor CreateLegalInvestor(string companyName , string nationalIdentifire, string registerationNumber)
        {
            var Investor = new Investor
            {
                Id = Guid.NewGuid(),    
                CreatedAt = DateTime.Now,
                InvestorType = InvestorType.LegalEntity,
                IsActive = true,    
            };

            return new LegalInvestor(Investor.Id, companyName, nationalIdentifire, registerationNumber);

        }
        public static Investor CreateIndividualInvestor(string firstName 
            , string lastName
            , string nationalCode)
        {
            var Investor = new Investor
            {
                Id = Guid.NewGuid(),
                CreatedAt = DateTime.Now,
                IsActive = true,
                InvestorType = InvestorType.Individual
            };            

            return new IndividualInvestor(Investor.Id, firstName , lastName , nationalCode);

            //return Investor;
        }

        protected Investor(InvestorType investorType)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            InvestorType = investorType;
            IsActive = true;
        }

        public void Active() => this.IsActive = true;
        public void DeActive() => this.IsActive = false;
    }
}
