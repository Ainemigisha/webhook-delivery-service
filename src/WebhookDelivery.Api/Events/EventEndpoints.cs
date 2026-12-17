using WebhookDelivery.Application;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Application.Events;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Api.Events;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/events");

        group.MapPost("/", async (PublishEventRequest request, IEventStore eventStore, ISubscriptionStore subscriptionStore, IDeliveryStore deliveryStore, ILoggerFactory loggerFactory, IUnitOfWork unitOfWork, CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("events");
            var webhookEvent = new WebhookEvent
            (
                Guid.NewGuid(),
                request.EventType,
                request.Payload.GetRawText(),
                DateTimeOffset.UtcNow
            );

            await eventStore.AddAsync(webhookEvent, cancellationToken);

            var subscriptions = await subscriptionStore.GetActiveForEventTypeAsync(request.EventType, cancellationToken);

            foreach (var subscription in subscriptions)
            {
                var delivery = new Delivery
                {
                    SubscriptionId = subscription.Id,
                    EventId = webhookEvent.Id

                };
                await deliveryStore.AddAsync(delivery, cancellationToken);

            }
            logger.LogInformation("Event logged Id: {Id}, EventType: {EventType}, Total: {deliveries}", webhookEvent.Id, webhookEvent.EventType, subscriptions.Count);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Results.Accepted($"/events/{webhookEvent.Id}", new PublishEventResponse(webhookEvent.Id, subscriptions.Count));
        });
    }
}
