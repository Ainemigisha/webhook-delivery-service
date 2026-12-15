using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.Api.Deliveries;

public record DeliveryResponse(Guid Id, Guid SubscriptionId, Guid EventId, string Status, int AttemptCount, DateTimeOffset? LastAttemptAt, string? LastError, DateTimeOffset CreatedAt)
{
    public static DeliveryResponse From (Delivery delivery)
        => new (delivery.Id, delivery.SubscriptionId, delivery.EventId, delivery.Status.ToString(), delivery.AttemptCount, delivery.LastAttemptAt, delivery.LastError, delivery.CreatedAt);
}