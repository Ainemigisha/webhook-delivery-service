using Microsoft.Extensions.Logging;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Events;

namespace WebhookDelivery.Application.Events;

public record PublishEventCommand(string EventType, string Payload);

public record PublishEventResult(Guid EventId, int DeliveriesCreated);

public class PublishEventHandler(
    IEventStore eventStore,
    ISubscriptionStore subscriptionStore,
    IDeliveryStore deliveryStore,
    IUnitOfWork unitOfWork,
    ILogger<PublishEventHandler> logger)
{
    public async Task<PublishEventResult> HandleAsync(PublishEventCommand command, CancellationToken cancellationToken)
    {
        var webhookEvent = new WebhookEvent(Guid.NewGuid(), command.EventType, command.Payload, DateTimeOffset.UtcNow);
        await eventStore.AddAsync(webhookEvent, cancellationToken);

        var subscriptions = await subscriptionStore.GetActiveForEventTypeAsync(command.EventType, cancellationToken);
        foreach (var subscription in subscriptions)
        {
            var delivery = new Delivery { SubscriptionId = subscription.Id, EventId = webhookEvent.Id };
            await deliveryStore.AddAsync(delivery, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Event {EventId} of type {EventType} received; created {DeliveryCount} deliveries",
            webhookEvent.Id, webhookEvent.EventType, subscriptions.Count);

        return new PublishEventResult(webhookEvent.Id, subscriptions.Count);
    }
}