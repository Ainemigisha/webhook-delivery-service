namespace WebhookDelivery.Domain.Events;

public record WebhookEvent(Guid Id, string EventType, string Payload, DateTimeOffset OccurredAt);