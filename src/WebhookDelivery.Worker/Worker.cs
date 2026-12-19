using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.Worker;

public class Worker( IServiceScopeFactory scopeFactory,ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var store = scope.ServiceProvider.GetRequiredService<IDeliveryStore>();

                var pedning = await store.GetPageAsync(DeliveryStatus.Pending, 1,20,stoppingToken);
                logger.LogInformation("Found {PendingCount} pending deliveries", pedning.Count);

            } 
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            } catch (Exception ex)
            {
                logger.LogError(ex, "Delivery round failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
