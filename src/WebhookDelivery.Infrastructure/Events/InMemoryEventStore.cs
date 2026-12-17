using System.Collections.Concurrent;
using WebhookDelivery.Application.Events;
using WebhookDelivery.Domain.Events;

namespace WebhookDelivery.Infrastructure.Events;

public class InMemoryEventStore : IEventStore
{
    readonly ConcurrentDictionary<Guid, WebhookEvent> _webhookevents = [];

    public Task AddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        _webhookevents.TryAdd(webhookEvent.Id, webhookEvent);
        return Task.CompletedTask;
    }

    public Task<WebhookEvent?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        _webhookevents.TryGetValue(id, out var webhookEvent);
        return Task.FromResult<WebhookEvent?>(webhookEvent);
    }
}