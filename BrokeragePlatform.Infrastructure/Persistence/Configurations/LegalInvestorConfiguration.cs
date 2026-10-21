using BrokeragePlatform.Domain.Models.Investors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence.Configurations
{
    internal class LegalInvestorConfiguration : IEntityTypeConfiguration<LegalInvestor>
    {
        public void Configure(EntityTypeBuilder<LegalInvestor> builder)
        {
            builder.ToTable("LegalInvestor");

            builder.HasKey(x => x.Id);
        
            builder.Property(x=>x.CompanyName).IsRequired().HasMaxLength(500);
            
            //builder.Property(x=>x.NationalIdentifier).IsRequired().HasMaxLength();

            builder.Property(x=>x.RegisterationNumber).IsRequired(false);
        }
    }
}
