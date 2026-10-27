using System;
using System.Collections.Generic;
using System.Text;

using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("Inventories");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ProductId)
            .IsUnique();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasOne(x => x.Product)
            .WithOne()
            .HasForeignKey<Inventory>(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
