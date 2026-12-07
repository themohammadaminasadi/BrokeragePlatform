using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.OMS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Infrastructure.Persitence.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(x => x.Id);

            builder.ToTable("Orders");

            builder.Property(x => x.Price)
                .HasConversion(
                    price => price == null ? (long?)null : price.Value,
                    value => value == null ? null : OrderPrice.Create(value.Value))
                .HasColumnName("Price");

            // OrderQuantity: تبدیل Value Object به long
            builder.Property(x => x.Quantity)
                .HasConversion(
                    quantity => quantity.Value,
                    value => OrderQuantity.Create(value))
                .HasColumnName("Quantity");

            // OrderNumber: تبدیل Value Object به string
            builder.Property(x => x.OrderNumber)
                .HasConversion(
                    orderNumber => orderNumber.Value,
                    value => OrderNumber.CreateFromValue(value))
                .HasColumnName("OrderNumber");


            builder.HasMany(x => x.OrderExecutions)
            .WithOne(x => x.Order)
            .HasForeignKey(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

            // رابطه Order و OrderHistory
            builder.HasMany(x => x.Histories)
                .WithOne()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
