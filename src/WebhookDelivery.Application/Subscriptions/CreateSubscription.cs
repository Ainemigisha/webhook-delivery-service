using Microsoft.Extensions.Logging;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Application.Subscriptions;

public record CreateSubscriptionCommand(string TargetUrl, string EventType, string Secret);

public record CreateSubscriptionResult(Subscription? Subscription, Dictionary<string, string[]> Errors)
{
    public bool IsValid => Errors.Count == 0;

    public static CreateSubscriptionResult Success(Subscription subscription) => new(subscription, []);

    public static CreateSubscriptionResult Invalid(Dictionary<string, string[]> errors) => new(null, errors);
}

public class CreateSubscriptionHandler(
    ISubscriptionStore store, 
    ILogger<CreateSubscriptionHandler> logger, 
    IUnitOfWork unitOfWork
)
{
    public async Task<CreateSubscriptionResult> HandleAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken)
    { 
            var errors = Validate(command);
            if (errors.Count > 0)
            {
                logger.LogWarning("The following fields were invalid : {InvalidFields}", string.Join(", ", errors.Keys));
                return CreateSubscriptionResult.Invalid(errors);
            }

            var subscription = new Subscription
            {
                TargetUrl = command.TargetUrl,
                EventType = command.EventType,
                Secret = command.Secret
            };

            await store.AddAsync(subscription, cancellationToken);
            
            await unitOfWork.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Subscription Saved Id: {SubscriptionId}, EventType: {EventType}, Target Url: {TargetUrl}",
                subscription.Id, subscription.EventType, subscription.TargetUrl);

            return CreateSubscriptionResult.Success(subscription);
    }

    private static Dictionary<string, string[]> Validate(CreateSubscriptionCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (!(Uri.TryCreate(command.TargetUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
        {
            errors["TargetUrl"] = ["TargetUrl must be an absolute https URL."];
        }
        if (string.IsNullOrWhiteSpace(command.EventType))
        {
            errors["EventType"] = ["EventType is required."];
        }
        if (string.IsNullOrEmpty(command.Secret) || command.Secret.Length < 16)
        {
            errors["Secret"] = ["Secret must be at least 16 characters."];
        }


        return errors;
    }

}