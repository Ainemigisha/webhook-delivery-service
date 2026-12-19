using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Infrastructure.Persistence.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.LastError).HasMaxLength(2000);
        builder.Property<uint>("Version").IsRowVersion();
        
        builder.HasOne<Subscription>().WithMany().HasForeignKey(d=> d.SubscriptionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WebhookEvent>().WithMany().HasForeignKey(d=> d.EventId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => new {d.Status, d.CreatedAt});


    }
}