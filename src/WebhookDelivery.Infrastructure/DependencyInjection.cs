using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WebhookDelivery.Application;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Application.Events;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Infrastructure.Deliveries;
using WebhookDelivery.Infrastructure.Events;
using WebhookDelivery.Infrastructure.Persistence;
using WebhookDelivery.Infrastructure.Subscriptions;

namespace WebhookDelivery.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Webhooks")
            ?? throw new InvalidOperationException("Connection string 'Webhooks' is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());

        services.AddScoped<ISubscriptionStore, EfSubscriptionStore>();
        services.AddScoped<IEventStore, EfEventStore>();
        services.AddScoped<IDeliveryStore, EfDeliveryStore>();

        services
            .AddOptions<DeliveryOptions>()
            .Bind(configuration.GetRequiredSection(DeliveryOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<IWebhookSender, HttpWebhookSender>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<DeliveryOptions>>().Value;
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }
}