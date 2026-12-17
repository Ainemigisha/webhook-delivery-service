using Microsoft.EntityFrameworkCore;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Domain.Subscriptions;
using WebhookDelivery.Infrastructure.Persistence;

namespace WebhookDelivery.Infrastructure.Subscriptions;

public class EfSubscriptionStore(AppDbContext db) : ISubscriptionStore
{
    public Task AddAsync(Subscription subscription, CancellationToken cancellationToken)
    {
        db.Subscriptions.Add(subscription);
        return Task.CompletedTask;
    }

    public Task<Subscription?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return db.Subscriptions.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Subscription>> GetActiveForEventTypeAsync(string eventType, CancellationToken cancellationToken)
    {
        return await db.Subscriptions.AsNoTracking().Where(s => s.IsActive && s.EventType == eventType)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Subscriptions
            .AsNoTracking()
            .OrderBy(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }
    
}