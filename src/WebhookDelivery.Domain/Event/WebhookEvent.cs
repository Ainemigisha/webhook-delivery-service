namespace WebhookDelivery.Domain.Event;

public record WebhookEvent(Guid Id, string EventType, string Payload, DateTimeOffset OccurredAt);