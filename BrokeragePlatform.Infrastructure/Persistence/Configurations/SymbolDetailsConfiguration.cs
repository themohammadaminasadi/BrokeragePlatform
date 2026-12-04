using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Domain.Entities.Market;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence.Configurations
{
    public class SymbolDetailsConfiguration : IEntityTypeConfiguration<SymbolDetails>
    {
        public void Configure(EntityTypeBuilder<SymbolDetails> builder)
        {
            builder.ToTable("SymbolDetail");

            builder
                .HasKey(x => x.SymbolDetailId);
        }
    }
}
