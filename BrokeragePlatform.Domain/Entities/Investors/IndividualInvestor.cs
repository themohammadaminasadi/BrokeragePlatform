using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection.Metadata;
using System.Text;

namespace BrokeragePlatform.Domain.Entities.Investors
{
    public class IndividualInvestor : Investor
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string NationalCode { get; set; }

        
        private IndividualInvestor()
        {
            
        }

        public IndividualInvestor(Guid investorId,string firstName , string lastName , string nationalCode)
        {
            
            this.FirstName = firstName;
            this.LastName = lastName;
            this.NationalCode = nationalCode;
        }
        public void SetFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentNullException("نام نمیتواند خالی باشد", nameof(firstName));
            }
            this.FirstName = firstName; 
        }
        public void SetLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentNullException("نام نمیتواند خالی باشد", nameof(lastName));
            }
            this.LastName = lastName;
        }

        public void SetNationalCode(string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode))
            {
                throw new ArgumentNullException("نام نمیتواند خالی باشد", nameof(nationalCode));
            }
            this.NationalCode = nationalCode;
        }
        internal IndividualInvestor(
    string firstName,
    string lastName,
    string nationalCode)
    : base(InvestorType.Individual)
        {
            SetFirstName(firstName);
            SetLastName(lastName);
            SetNationalCode(nationalCode);
        }
    }
}
