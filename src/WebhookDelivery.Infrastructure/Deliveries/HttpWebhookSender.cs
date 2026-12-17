using System.Security.Cryptography;
using System.Text;
using WebhookDelivery.Application.Deliveries;
using WebhookDelivery.Domain.Events;
using WebhookDelivery.Domain.Subscriptions;

namespace WebhookDelivery.Infrastructure.Deliveries;

public class HttpWebhookSender(HttpClient httpClient) : IWebhookSender
{

    private readonly HttpClient _httpClient = httpClient;

    public async Task<SendResult> SendAsync(Subscription subscription, WebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        using var request = BuildRequest(subscription, webhookEvent);
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var statusCode = (int)response.StatusCode;
            if (response.IsSuccessStatusCode)
            {
                return new SendResult(true, statusCode, null);
            }
            else
            {
                return new SendResult(false, statusCode, $"Receiver returned {(int)response.StatusCode}");
            }
        }
        catch (HttpRequestException ex)
        {
            return new SendResult(false, null, ex.Message);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {

            return new SendResult(false, null, "Request timed out");
        }
    }

    private static HttpRequestMessage BuildRequest(Subscription subscription, WebhookEvent webhookEvent)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, subscription.TargetUrl)
        {
            Content = new StringContent(webhookEvent.Payload, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("X-Event-Id", webhookEvent.Id.ToString());
        request.Headers.Add("X-Event-Type", webhookEvent.EventType);
        request.Headers.Add("X-Signature", $"sha256={ComputeSignature(webhookEvent.Payload, subscription.Secret)}");

        return request;
    }

    private static string ComputeSignature(string payload, string secret)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
        byte[] bodyBytes = Encoding.UTF8.GetBytes(payload);
        byte[] hash = HMACSHA256.HashData(keyBytes, bodyBytes);
        string signature = Convert.ToHexStringLower(hash);

        return signature;
    }



}