namespace WebhookDelivery.Domain.Deliveries;

public enum DeliveryStatus
{
    Pending,
    Succeeded,
    Failed,
    DeadLettered
}