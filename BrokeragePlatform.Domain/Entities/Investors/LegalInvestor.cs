using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Investors
{
    public class LegalInvestor : Investor
    {

        public string NationalIdentifier { get; private set; }

        public string CompanyName { get; private set; }

        public string? RegisterationNumber { get; private set; }

        private LegalInvestor()
        {

        }
        internal LegalInvestor(Guid investorId,string companyName , string nationalIdentifire , string registerationNumber)
        {

            SetCompanyName(companyName);
            SetNationalIdentifier(nationalIdentifire);
            this.RegisterationNumber = string.IsNullOrWhiteSpace(registerationNumber) ? null : registerationNumber.Trim();
            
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
            if (string.IsNullOrEmpty(nationalIdentifier) || nationalIdentifier.Length <= 0)
            {
                throw new ArgumentException("شناسه ملی شرکت نمیتواند خالی باشد",nameof(nationalIdentifier));
            }

            NationalIdentifier = nationalIdentifier;    
        }

        internal LegalInvestor(
    string companyName,
    string nationalIdentifier,
    string registrationNumber)
    : base(InvestorType.LegalEntity)
        {
            SetCompanyName(companyName);
            SetNationalIdentifier(nationalIdentifier);

            RegisterationNumber =
                string.IsNullOrWhiteSpace(registrationNumber)
                    ? null
                    : registrationNumber.Trim();
        }
    }
}
