using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebhookDelivery.Api.Deliveries;
using WebhookDelivery.Api.Errors;
using WebhookDelivery.Api.Events;
using WebhookDelivery.Api.Subscriptions;
using WebhookDelivery.Application;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Application.Events;
using WebhookDelivery.Application.Subscriptions;
using WebhookDelivery.Infrastructure;
using WebhookDelivery.Infrastructure.Deliveries;
using WebhookDelivery.Infrastructure.Events;
using WebhookDelivery.Infrastructure.Persistence;
using WebhookDelivery.Infrastructure.Subscriptions;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddAuthentication().AddJwtBearer();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin", policy => policy.RequireRole("admin"));

builder.Services.AddCors(options =>
{
   options.AddPolicy("Dashboards", policy => 
       policy.WithOrigins("http://localhost:4200", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()); 
});
builder.Services.AddHealthChecks();


builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


var app = builder.Build();

app.UseExceptionHandler();
app.UseCors("Dashboards");
app.UseAuthentication();
app.UseAuthorization();

if(app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "SaccoHub Webhooks v1"));
}
app.MapSubscriptionEndpoints();
app.MapEventEndpoints();
app.MapDeliveryEndpoints();
app.MapHealthChecks("/health").AllowAnonymous();


app.Run();
