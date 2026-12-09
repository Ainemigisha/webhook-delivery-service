namespace WebhookDelivery.Domain.Subscriptions;

public class Subscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string TargetUrl { get; init; }
    public required string EventType { get; init; }
    public required string Secret { get; init; }
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public void Deactivate()
    {
        IsActive = false;
    }



}
