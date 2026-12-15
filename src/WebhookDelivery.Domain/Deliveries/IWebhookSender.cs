using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Domain.Deliveries;

public interface IWebhookSender
{
    Task<SendResult> SendAsync(Subscription subscription, WebhookEvent webhookEvent, CancellationToken cancellationToken);
}