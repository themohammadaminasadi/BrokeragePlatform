using BrokeragePlatform.Domain.Entities.Market;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence.Configurations.Market
{
    internal class SymbolDetailConfiguration : IEntityTypeConfiguration<SymbolDetails>
    {
        public void Configure(EntityTypeBuilder<SymbolDetails> builder)
        {
            builder.ToTable("SymbolDetail"); 
        }
    }
}
