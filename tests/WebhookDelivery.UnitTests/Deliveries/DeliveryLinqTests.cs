using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.UnitTests.Deliveries;

public class DeliveryLinqTests
{
    private static readonly Guid SmsService = Guid.NewGuid();
    private static readonly Guid MobileApp = Guid.NewGuid();
    private static readonly Guid Accounting = Guid.NewGuid();

    private readonly List<Delivery> _deliveries;

    public DeliveryLinqTests()
    {
        _deliveries =
         [
            Succeeded(SmsService),
            Succeeded(MobileApp),
            Succeeded(Accounting),
            Succeeded(SmsService),
            Failed(SmsService, times: 2),
            Failed(MobileApp, times: 1),
            Failed(SmsService, times: 3),
            DeadLettered(Accounting),
            Pending(MobileApp),
            Pending(Accounting)
         ];
    }


    [Fact]
    public void SampleData_HasTenDeliveries()
    {
        Assert.Equal(10, _deliveries.Count);
    }

    [Fact]
    public void SampleData_Where_FailedStatus_ReturnsOnlyFailedDeliveries()
    {
        var failed = _deliveries.Where(d => d.Status == DeliveryStatus.Failed).ToList();
        foreach (var delivery in failed)
        {
            Assert.Equal(DeliveryStatus.Failed, delivery.Status);
        }

        Assert.Equal(3, failed.Count);
    }

    [Fact]
    public void SampleData_Where_SmsService_ReturnsAllSmsDeliveries()
    {
        Assert.Equal(4, _deliveries.Where(d => d.SubscriptionId == SmsService).ToList().Count);
    }

    [Fact]
    public void SampleData_Where_FailedForSmsService_ReturnsBoth()
    {
        Assert.Equal(2, _deliveries.Where(d => d.SubscriptionId == SmsService && d.Status == DeliveryStatus.Failed).ToList().Count);
    }



    private static Delivery Pending(Guid SubscriptionId)
    {
        return new Delivery { SubscriptionId = SubscriptionId, EventId = Guid.NewGuid() };
    }


    private static Delivery Succeeded(Guid SubscriptionId)
    {
        var delivery = Pending(SubscriptionId);
        delivery.MarkSucceeded();
        return delivery;
    }

    private static Delivery Failed(Guid SubscriptionId, int times)
    {
        var delivery = Pending(SubscriptionId);
        for (var i = 0; i < times; i++)
        {
            delivery.MarkFailed("Reciever returned 500");
        }
        return delivery;

    }

    private static Delivery DeadLettered(Guid subscriptionId)
    {
        return Failed(subscriptionId, Delivery.MaxAttempts);
    }


}