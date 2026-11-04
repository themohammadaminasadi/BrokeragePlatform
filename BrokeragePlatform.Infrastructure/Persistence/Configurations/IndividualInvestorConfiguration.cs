using BrokeragePlatform.Domain.Entities.Investors;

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
            builder.ToTable("Individuals");
        }
    }
}
