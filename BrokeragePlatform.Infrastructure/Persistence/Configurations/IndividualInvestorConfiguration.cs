using BrokeragePlatform.Domain.Models.Investors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence.Configurations
{
    internal class IndividualInvestorConfiguration : IEntityTypeConfiguration<IndividualInvestor>
    {
        public void Configure(EntityTypeBuilder<IndividualInvestor> builder)
        {
            throw new NotImplementedException();
        }
    }
}
