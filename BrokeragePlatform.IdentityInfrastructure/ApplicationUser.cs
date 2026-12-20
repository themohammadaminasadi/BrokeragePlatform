using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.IdentityInfrastructure
{
    public class ApplicationUser : IdentityUser
    {
        public string NationalCode { get; set; }
        public string VerifiedIdentity { get; set; }
    }
}
