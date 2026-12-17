using System.Collections.Concurrent;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Infrastructure.Subscriptions;

public class InMemorySubscriptionStore() : ISubscriptionStore
{
    readonly ConcurrentDictionary<Guid, Subscription> _subscriptions = [];

    public Task AddAsync(Subscription subscription, CancellationToken cancellationToken)
    {
        _subscriptions.TryAdd(subscription.Id, subscription);
        return Task.CompletedTask;
    }

    public Task<Subscription?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        _subscriptions.TryGetValue(id, out var subscription);
        return Task.FromResult<Subscription?>(subscription);

    }

    public Task<IReadOnlyList<Subscription>> GetActiveForEventTypeAsync(string eventType, CancellationToken cancellationToken)
    {
        IReadOnlyList<Subscription> subs = _subscriptions.Values.Where(s => s.IsActive == true && s.EventType == eventType).ToList();
        return Task.FromResult(subs);
    }

    public Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Subscription> subscriptions = [.. _subscriptions.Values];
        return Task.FromResult(subscriptions);
    }


}