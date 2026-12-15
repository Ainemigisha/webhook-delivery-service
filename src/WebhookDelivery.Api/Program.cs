using WebhookDelivery.Api.Deliveries;
using WebhookDelivery.Api.Events;
using WebhookDelivery.Api.Subscriptions;
using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;
using WebhookDelivery.Infrastructure.Deliveries;
using WebhookDelivery.Infrastructure.Events;
using WebhookDelivery.Infrastructure.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ISubscriptionStore, InMemorySubscriptionStore> ();
builder.Services.AddSingleton<IEventStore, InMemoryEventStore> ();
builder.Services.AddSingleton<IDeliveryStore, InMemoryDeliveryStore> ();


builder.Services.AddHttpClient<IWebhookSender, HttpWebhookSender>();

var app = builder.Build();

app.MapSubscriptionEndpoints();
app.MapEventEndpoints();
app.MapDeliveryEndpoints();

app.Run();
