using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Application.Deliveries;

public interface IWebhookSender
{
    Task<SendResult> SendAsync(Subscription subscription, WebhookEvent webhookEvent, CancellationToken cancellationToken);
}