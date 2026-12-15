using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Api.Subscriptions;

public record CreateSubscriptionRequest(string TargetUrl, string EventType, string Secret);

public record SubscriptionResponse(Guid Id, string TargetUrl, string EventType, bool IsActive, DateTimeOffset CreatedAt)
{
    public static SubscriptionResponse From (Subscription subscription) 
    => new (subscription.Id, subscription.TargetUrl, subscription.EventType, subscription.IsActive, subscription.CreatedAt); 
}