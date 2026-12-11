namespace WebhookDelivery.Domain.Deliveries;

public record SendResult(bool Success, int? StatusCode, string? Error);