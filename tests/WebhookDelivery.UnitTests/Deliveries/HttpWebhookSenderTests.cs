using System.Net;
using System.Security.Cryptography;
using System.Text;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;
using WebhookDelivery.Infrastructure.Deliveries;

namespace WebhookDelivery.UnitTests.Deliveries;

public class HttpWebhookSenderTests
{
    [Fact]
    public async Task SendReceiverReturns200_ReturnSuccess()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK);
        var sender = new HttpWebhookSender(new HttpClient(handler));

        var result = await sender.SendAsync(CreateSubScription(), CreateEvent(), CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(200, result.StatusCode);
        Assert.Null(result.Error);

    }

    [Fact]
    public async Task SendAsync_ReceiverReturns500_ReturnsFailureWithStatusCode()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.InternalServerError);
        var sender = new HttpWebhookSender(new HttpClient(handler));

        var result = await sender.SendAsync(CreateSubScription(), CreateEvent(), CancellationToken.None);
        Assert.False(result.Success);
        Assert.Equal(500, result.StatusCode);
        Assert.Equal("Receiver returned 500", result.Error);

    }

    [Fact]
    public async Task SendAsync_AddsSignatureThatReceiverCanVerify()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK);
        var sender = new HttpWebhookSender(new HttpClient(handler));

        var subscription = CreateSubScription();
        var ev = CreateEvent();

        await sender.SendAsync(subscription, ev, CancellationToken.None);

        var xSignature = handler.LastRequest!.Headers.GetValues("X-Signature").Single();
        Assert.Equal(ev.Payload,handler.LastRequestBody);
        
        byte[] keyBytes = Encoding.UTF8.GetBytes(subscription.Secret);
        byte[] bodyBytes = Encoding.UTF8.GetBytes(handler.LastRequestBody!);
        byte[] hash = HMACSHA256.HashData(keyBytes, bodyBytes);
        string signature = Convert.ToHexStringLower(hash);

        var expected = $"sha256={signature}";
        Assert.Equal(expected, xSignature);



    }

    private static Subscription CreateSubScription()
    {
        return new Subscription
        {
            TargetUrl = "https://sms.example.test/webhooks",
            EventType = "deposit.received",
            Secret = "test-secret"
        };
    }

    private static WebhookEvent CreateEvent()
    {
        return new WebhookEvent(
            Guid.NewGuid(),
            "deposit.received",
            """{"memberId":"M-1042","amountUgx":50000,"agentId":"A-17"}""",
            DateTimeOffset.UtcNow
        );
    }
}