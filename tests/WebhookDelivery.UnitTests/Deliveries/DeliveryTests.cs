using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.UnitTests.Deliveries;

public class DeliveryTests
{
    [Fact]
    public void MarkSucceeded_SetsStatusToSucceeded()
    {
        var delivery = CreateDelivery();
        delivery.MarkSucceeded();

        Assert.Equal(DeliveryStatus.Succeeded, delivery.Status);
        Assert.Equal(1, delivery.AttemptCount);
        Assert.Null(delivery.LastError);

    }


    [Fact]
    public void MarkFailed_OnFirstFailure_SetsStatusToFailed()
    {
        var delivery = CreateDelivery();

        delivery.MarkFailed("SMS service returned 500");

        Assert.Equal(DeliveryStatus.Failed, delivery.Status);
        Assert.Equal(1, delivery.AttemptCount);
        Assert.Equal("SMS service returned 500", delivery.LastError);

    }

    [Fact]
    public void MarkFailed_AtMaxAttempts_SetsStatusToDeadLettered()
    {
        var delivery = CreateDelivery();

        for (int i = 0; i < Delivery.MaxAttempts; i++)
        {
            delivery.MarkFailed("error");
        }

        Assert.Equal(DeliveryStatus.DeadLettered, delivery.Status);
        Assert.Equal(Delivery.MaxAttempts, delivery.AttemptCount);
    }

    [Fact]
    public void MarkFailed_AfterSuccess_Throws()
    {
        var delivery = CreateDelivery();

        delivery.MarkSucceeded();

        Assert.Throws<InvalidOperationException>(() => delivery.MarkFailed("late error"));
    }


    private static Delivery CreateDelivery()
    {
        return new Delivery
        {
            SubscriptionId = Guid.NewGuid(),
            EventId = Guid.NewGuid()
        };
    }
}