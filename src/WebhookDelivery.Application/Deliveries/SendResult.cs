namespace WebhookDelivery.Application.Deliveries;

public record SendResult(bool Success, int? StatusCode, string? Error);