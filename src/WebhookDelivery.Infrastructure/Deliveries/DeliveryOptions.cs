
using System.ComponentModel.DataAnnotations;

namespace WebhookDelivery.Infrastructure.Deliveries;

public class DeliveryOptions
{
    public const string SectionName = "Delivery";

    [Range(1,120)]
    public int TimeoutSeconds {get; set;} = 10;
}
