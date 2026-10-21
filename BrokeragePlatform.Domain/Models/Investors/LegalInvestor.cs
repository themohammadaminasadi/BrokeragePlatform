using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Investors
{
    public class LegalInvestor : Investor
    {
        public Guid InvestorId { get; private set; }

        public string NationalIdentifier { get; private set; }

        public string CompanyName { get; private set; }

        public string? RegisterationNumber { get; private set; }

        public Investor Investor { get; set; }
        private LegalInvestor()
        {

        }
        internal LegalInvestor(Guid Id,string companyName , string nationalIdentifire , string registerationNumber)
        {
            SetCompanyName(companyName);
            SetNationalIdentifier(nationalIdentifire);
            this.RegisterationNumber = string.IsNullOrWhiteSpace(registerationNumber) ? null : registerationNumber.Trim();
            this.InvestorId = Id;  
        }

        public void SetCompanyName(string companyName) 
        {
            if (string.IsNullOrEmpty(companyName)) 
            {
                throw new ArgumentException("نام شرکت نمیتواند خالی باشد",nameof(companyName));
            }
            CompanyName = companyName;  
        }

        public void SetNationalIdentifier(string nationalIdentifier)
        {
            if (string.IsNullOrEmpty(NationalIdentifier) || NationalIdentifier.Length <= 0)
            {
                throw new ArgumentException("شناسه ملی شرکت نمیتواند خالی باشد",nameof(nationalIdentifier));
            }

            NationalIdentifier = nationalIdentifier;    
        }

        public void LegalProfile(string companyName, string nationalIdentifier , string registerationNumber)
        {
            SetCompanyName(companyName);
            SetNationalIdentifier(nationalIdentifier);
            this.RegisterationNumber = string.IsNullOrWhiteSpace(registerationNumber) ? null : registerationNumber.Trim();
        }
    }
}
