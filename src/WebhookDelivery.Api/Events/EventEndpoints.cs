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

        group.MapPost("/", async (PublishEventRequest request, PublishEventHandler handler, CancellationToken cancellationToken) =>
        {

            var command = new PublishEventCommand(request.EventType, request.Payload.GetRawText());
            var result = await handler.HandleAsync(command, cancellationToken);
            
            return Results.Accepted($"/events/{result.EventId}", new PublishEventResponse(result.EventId, result.DeliveriesCreated));
        });
    }
}
