using WebhookDelivery.Domain.Deliveries;
using WebhookDelivery.Domain.Subscriptions;
using WebhookDelivery.Infrastructure.Deliveries;
using WebhookDelivery.Infrastructure.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ISubscriptionStore, InMemorySubscriptionStore> ();
builder.Services.AddHttpClient<IWebhookSender, HttpWebhookSender>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
