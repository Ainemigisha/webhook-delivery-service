using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Infrastructure.Persistence.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.TargetUrl).IsRequired().HasMaxLength(2048);
        builder.Property(s => s.EventType).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Secret).IsRequired().HasMaxLength(256);

        builder.HasIndex(s => new {s.EventType, s.IsActive});
    }
}