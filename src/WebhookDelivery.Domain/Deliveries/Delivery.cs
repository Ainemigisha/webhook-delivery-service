namespace WebhookDelivery.Domain.Deliveries;

public class Delivery
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public required Guid SubscriptionId { get; init; } = Guid.NewGuid();
    public required Guid EventId { get; init; }
    public DeliveryStatus Status { get; private set; } = DeliveryStatus.Pending;
    public int AttemptCount { get; private set; } = 0;
    public DateTimeOffset? LastAttemptAt { get; private set; }
    public string? LastError { get; private set; }


    public const int MaxAttempts = 5;

    public void MarkSucceeded()
    {
        AttemptCount += 1;
        LastAttemptAt = DateTimeOffset.UtcNow;
        LastError = null;
        Status = DeliveryStatus.Succeeded;
    }

    public void MarkFailed(string error)
    {
        if (Status == DeliveryStatus.Succeeded)
            throw new InvalidOperationException("A succeeded delivery cannot be marked as failed.");

        AttemptCount++;
        LastAttemptAt = DateTimeOffset.UtcNow;
        LastError = error;
        if (AttemptCount >= MaxAttempts)
        {
            Status = DeliveryStatus.DeadLettered;
        }
        else
        {
            Status = DeliveryStatus.Failed;
        }

    }



}