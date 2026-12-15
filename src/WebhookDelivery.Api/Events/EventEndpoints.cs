using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Api.Events;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/events");

        group.MapPost("/", async(PublishEventRequest request, IEventStore eventStore, ISubscriptionStore subscriptionStore, IDeliveryStore deliveryStore, CancellationToken cancellationToken) =>
        {
            var webhookEvent = new WebhookEvent
            (
                Guid.NewGuid(),
                request.EventType,
                request.Payload.GetRawText(),
                DateTimeOffset.UtcNow
            );

            await eventStore.AddAsync(webhookEvent, cancellationToken);

            var subscriptions = await subscriptionStore.GetActiveForEventTypeAsync(request.EventType, cancellationToken);
             
            foreach(var subscription in subscriptions)
            {
                var delivery = new Delivery
                {
                    SubscriptionId = subscription.Id,
                    EventId = webhookEvent.Id

                };
                await deliveryStore.AddAsync(delivery,cancellationToken); 
            }

            return Results.Accepted($"/events/{webhookEvent.Id}", new PublishEventResponse(webhookEvent.Id,subscriptions.Count));
        });
    }
}
