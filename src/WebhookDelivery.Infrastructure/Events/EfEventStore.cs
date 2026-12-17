using Microsoft.EntityFrameworkCore;
using WebhookDelivery.Application.Events;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Infrastructure.Persistence;

namespace WebhookDelivery.Infrastructure.Events;

public class EfEventStore(AppDbContext db) : IEventStore
{
    public Task AddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        db.Events.Add(webhookEvent);
        return Task.CompletedTask;
    }

    public Task<WebhookEvent?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return db.Events.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }
}
