namespace WebhookDelivery.Domain.Events;

public interface IEventStore
{
    Task AddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken);
    Task<WebhookEvent?> FindAsync(Guid id, CancellationToken cancellationToken);
}