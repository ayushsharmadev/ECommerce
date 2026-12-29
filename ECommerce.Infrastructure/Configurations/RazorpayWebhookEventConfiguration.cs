using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configurations;

public sealed class RazorpayWebhookEventConfiguration : IEntityTypeConfiguration<RazorpayWebhookEvent>
{
    public void Configure(EntityTypeBuilder<RazorpayWebhookEvent> builder)
    {
        builder.ToTable("RazorpayWebhookEvents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventId).IsRequired().HasMaxLength(150);
        builder.Property(x => x.EventType).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(30);
        builder.Property(x => x.GatewayPaymentId).HasMaxLength(200);
        builder.Property(x => x.LastErrorKey).HasMaxLength(100);
        builder.HasIndex(x => x.EventId).IsUnique();
        builder.HasIndex(x => new { x.Status, x.NextAttemptAtUtc });
    }
}