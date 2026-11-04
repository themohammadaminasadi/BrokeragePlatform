using BrokeragePlatform.Domain.Entities.Market;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Persistence.Configurations.Market
{
    internal class MarkertConfiguration : IEntityTypeConfiguration<BrokeragePlatform.Domain.Entities.Market.Market>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Market.Market> builder)
        {
            builder.ToTable("Market");
        }
    }
}
