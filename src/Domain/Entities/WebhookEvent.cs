using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;

public class WebhookEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public string Payload { get; set; }
}