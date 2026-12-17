using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Application.Subscriptions;

public interface ISubscriptionStore
{
    Task AddAsync(Subscription subscription, CancellationToken cancellationToken);
    Task<Subscription?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Subscription>> GetActiveForEventTypeAsync(string eventType, CancellationToken cancellationToken);

}