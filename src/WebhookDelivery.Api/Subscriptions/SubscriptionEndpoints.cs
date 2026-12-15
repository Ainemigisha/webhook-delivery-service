using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Api.Subscriptions;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/subscriptions");

        group.MapPost("/", async (CreateSubscriptionRequest request, ISubscriptionStore store, CancellationToken cancellationToken) =>
        {
            var subscription = new Subscription
            {
                TargetUrl = request.TargetUrl,
                EventType = request.EventType,
                Secret = request.Secret
            };

            await store.AddAsync(subscription, cancellationToken);

            return Results.Created($"/subscriptions/{subscription.Id}", SubscriptionResponse.From(subscription));
        });

        group.MapGet("/", async (ISubscriptionStore store, CancellationToken cancellationToken) =>
        {
            var subscriptions = await store.GetAllAsync(cancellationToken);

            return Results.Ok(subscriptions.Select(s => SubscriptionResponse.From(s)));

        });

        group.MapGet("/{id:guid}", async (Guid id,ISubscriptionStore store, CancellationToken cancellationToken) =>
        {
           
            var subscription = await store.FindAsync(id, cancellationToken);

            return subscription != null ? Results.Ok(SubscriptionResponse.From(subscription)) :  Results.NotFound();


        });

        group.MapDelete("/{id:guid}", async (Guid id,ISubscriptionStore store, CancellationToken cancellationToken) =>
        {
           
            var subscription = await store.FindAsync(id, cancellationToken);

            if (subscription is null)
            {
                return Results.NotFound();
            }
            subscription.Deactivate();
            return Results.NoContent();
           
        });

        
    }
}