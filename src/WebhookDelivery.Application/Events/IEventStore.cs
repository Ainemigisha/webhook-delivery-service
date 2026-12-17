using WebhookDelivery.Domain.Events;

namespace WebhookDelivery.Application.Events;

public interface IEventStore
{
    Task AddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken);
    Task<WebhookEvent?> FindAsync(Guid id, CancellationToken cancellationToken);
}