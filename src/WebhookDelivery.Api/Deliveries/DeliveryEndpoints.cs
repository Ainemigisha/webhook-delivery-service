using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.Api.Deliveries;

public static class DeliveryEndpoints
{
    public static void MapDeliveryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/deliveries");

        group.MapGet("/", async (IDeliveryStore deliveryStore,
            CancellationToken cancellationToken,
            DeliveryStatus? status,
            int page = 1,
            int pageSize = 20) =>
        {
            var deliveries = await deliveryStore.GetPageAsync(status, page, pageSize, cancellationToken);

            return Results.Ok(deliveries.Select(d => DeliveryResponse.From(d)));
        });
    }
}