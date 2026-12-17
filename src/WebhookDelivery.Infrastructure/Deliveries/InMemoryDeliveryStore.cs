using System.Collections.Concurrent;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.Infrastructure.Events;

public class InMemoryDeliveryStore : IDeliveryStore
{
    readonly ConcurrentDictionary<Guid, Delivery> _deliveries = [];


    public Task AddAsync(Delivery delivery, CancellationToken cancellationToken)
    {
        _deliveries.TryAdd(delivery.Id, delivery);
        return Task.CompletedTask;
    }


    public Task<IReadOnlyList<Delivery>> GetPageAsync(DeliveryStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        IEnumerable<Delivery> query = _deliveries.Values;

        if (status is not null)
        {
            query = query.Where(d => d.Status == status);
        }

        IReadOnlyList<Delivery> pageOfDeliveries = query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(pageOfDeliveries);
    }
}