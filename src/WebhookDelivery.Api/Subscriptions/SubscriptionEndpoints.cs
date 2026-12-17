using WebhookDelivery.Application;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Api.Subscriptions;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {

        var group = app.MapGroup("/subscriptions").RequireAuthorization();

        _ = group.MapPost("/", async (CreateSubscriptionRequest request, ISubscriptionStore store, ILoggerFactory loggerFactory, IUnitOfWork unitOfWork, CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("subscriptions");
            var errors = Validate(request);
            if (errors.Count > 0)
            {
                logger.LogWarning("The following fields were invalid : {fields}", string.Join(", ", errors.Keys));
                return Results.ValidationProblem(errors);
            }

            var subscription = new Subscription
            {
                TargetUrl = request.TargetUrl,
                EventType = request.EventType,
                Secret = request.Secret
            };

            await store.AddAsync(subscription, cancellationToken);
            logger.LogInformation("Subscription Saved Id: {Id}, EventType: {EventType}, Target Url: {TargetUrl}",
                subscription.Id, subscription.EventType, subscription.TargetUrl);

            
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Results.Created($"/subscriptions/{subscription.Id}", SubscriptionResponse.From(subscription));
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

        group.MapDelete("/{id:guid}", async (Guid id, ISubscriptionStore store, IUnitOfWork unitOfWork, CancellationToken cancellationToken) =>
        {

            var subscription = await store.FindAsync(id, cancellationToken);

            if (subscription is null)
            {
                return Results.NotFound();
            }
            subscription.Deactivate();

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Results.NoContent();

        }).RequireAuthorization("Admin");


    }

    private static Dictionary<string, string[]> Validate(CreateSubscriptionRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (!(Uri.TryCreate(request.TargetUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
        {
            errors["TargetUrl"] = ["TargetUrl must be an absolute https URL."];
        }
        if (string.IsNullOrWhiteSpace(request.EventType))
        {
            errors["EventType"] = ["EventType is required."];
        }
        if (string.IsNullOrEmpty(request.Secret) || request.Secret.Length < 16)
        {
            errors["Secret"] = ["Secret must be at least 16 characters."];
        }


        return errors;
    }
}