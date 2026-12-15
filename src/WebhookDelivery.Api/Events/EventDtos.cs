using System.Text.Json;

namespace WebhookDelivery.Api.Events;

public record PublishEventRequest(string EventType, JsonElement Payload);

public record PublishEventResponse(Guid EventId, int DeliveriesCreated);