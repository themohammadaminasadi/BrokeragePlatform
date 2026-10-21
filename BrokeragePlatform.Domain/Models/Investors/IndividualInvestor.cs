using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection.Metadata;
using System.Text;

namespace BrokeragePlatform.Domain.Models.Investors
{
    public class IndividualInvestor : Investor
    {
        public Guid InvestorId { get; private set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string NationalCode { get; set; }

        
        private IndividualInvestor()
        {
            
        }

        public IndividualInvestor(Guid Id,string firstName , string lastName , string nationalCode)
        {
            this.InvestorId = Id;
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
        public void Add(string firstName, string lastName, string nationalcode)
        {

            SetFirstName(firstName);
            SetLastName(lastName);
            SetNationalCode(nationalcode);
        }
    }
}
