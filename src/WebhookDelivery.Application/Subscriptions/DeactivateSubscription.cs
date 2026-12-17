
using Microsoft.Extensions.Logging;

namespace WebhookDelivery.Application.Subscriptions;

public class DeactivateSubscriptionHandler(
    ISubscriptionStore store, 
    ILogger<DeactivateSubscriptionHandler> logger, 
    IUnitOfWork unitOfWork
)
{
    public async Task<bool> HandleAsync(Guid subscriptionId, CancellationToken cancellationToken)
    {
         var subscription = await store.FindAsync(subscriptionId, cancellationToken);

            if (subscription is null)
            {
                return false;
            }
            subscription.Deactivate();

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
    }
}