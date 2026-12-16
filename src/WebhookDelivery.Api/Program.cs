using Microsoft.Extensions.Options;
using WebhookDelivery.Api.Deliveries;
using WebhookDelivery.Api.Errors;
using WebhookDelivery.Api.Events;
using WebhookDelivery.Api.Subscriptions;
using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;
using WebhookDelivery.Infrastructure.Deliveries;
using WebhookDelivery.Infrastructure.Events;
using WebhookDelivery.Infrastructure.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ISubscriptionStore, InMemorySubscriptionStore>();
builder.Services.AddSingleton<IEventStore, InMemoryEventStore>();
builder.Services.AddSingleton<IDeliveryStore, InMemoryDeliveryStore>();


builder.Services
    .AddOptions<DeliveryOptions>()
    .Bind(builder.Configuration.GetSection(DeliveryOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHttpClient<IWebhookSender, HttpWebhookSender>((serviceProvider,client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<DeliveryOptions>>().Value;
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapSubscriptionEndpoints();
app.MapEventEndpoints();
app.MapDeliveryEndpoints();


app.Run();
