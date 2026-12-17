namespace WebhookDelivery.Domain.Deliveries;

public interface IDeliveryStore
{
    Task AddAsync(Delivery delivery, CancellationToken cancellationToken);
    Task<IReadOnlyList<Delivery>> GetPageAsync(DeliveryStatus? status, int page, int pageSize, CancellationToken cancellationToken);
}