using Microsoft.EntityFrameworkCore;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Infrastructure.Persistence;

namespace WebhookDelivery.Infrastructure.Deliveries;

public class EfDeliveryStore(AppDbContext db) : IDeliveryStore
{
    public Task AddAsync(Delivery delivery, CancellationToken cancellationToken)
    {
        db.Deliveries.Add(delivery);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Delivery>> GetPageAsync(DeliveryStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<Delivery> query = db.Deliveries.AsNoTracking();

        if (status is not null)
        {
            query = query.Where(d => d.Status == status);
        }

        return await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}