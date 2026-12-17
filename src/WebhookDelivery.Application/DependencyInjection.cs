using Microsoft.Extensions.DependencyInjection;
using WebhookDelivery.Application.Events;
using WebhookDelivery.Application.Subscriptions;

namespace WebhookDelivery.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PublishEventHandler>();
        services.AddScoped<CreateSubscriptionHandler>();
        services.AddScoped<DeactivateSubscriptionHandler>();
        // more handlers here as they are added
        return services;
    }
}