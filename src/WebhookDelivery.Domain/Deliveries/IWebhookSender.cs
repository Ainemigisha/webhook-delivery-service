using WebhookDelivery.Domain.Event;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Domain.Deliveries;

public interface IWebhookSender
{
    Task<SendResult> SendAsync(Subscription subscription, WebhookEvent webhookEvent, CancellationToken cancellationToken);
}