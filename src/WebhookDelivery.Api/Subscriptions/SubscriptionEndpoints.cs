using WebhookDelivery.Application;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Api.Subscriptions;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {

        var group = app.MapGroup("/subscriptions").RequireAuthorization();

        _ = group.MapPost("/", async (CreateSubscriptionRequest request, CreateSubscriptionHandler handler, CancellationToken cancellationToken) =>
        {
            var command = new CreateSubscriptionCommand(request.TargetUrl,request.EventType, request.Secret);
            var result = await handler.HandleAsync(command, cancellationToken);

            if(!result.IsValid)
                return Results.ValidationProblem(result.Errors);
            else
            {
                return Results.Created($"/subscriptions/{result.Subscription!.Id}", SubscriptionResponse.From(result.Subscription!));
            }


            
        }).RequireAuthorization("Admin");

        group.MapGet("/", async (ISubscriptionStore store, CancellationToken cancellationToken) =>
        {
            var subscriptions = await store.GetAllAsync(cancellationToken);

            return TypedResults.Ok(subscriptions.Select(s => SubscriptionResponse.From(s)));

        });

        group.MapGet("/{id:guid}", async (Guid id, ISubscriptionStore store, CancellationToken cancellationToken) =>
        {

            var subscription = await store.FindAsync(id, cancellationToken);

            return subscription != null ? Results.Ok(SubscriptionResponse.From(subscription)) : Results.NotFound();
        });

        group.MapDelete("/{id:guid}", async (Guid id, DeactivateSubscriptionHandler handler, IUnitOfWork unitOfWork, CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);

            if (!result)
            {
                return Results.NotFound();
            }
            return Results.NoContent();

        }).RequireAuthorization("Admin");


    }

   
}