using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;

public class KamiPayWebhookEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public KamiPayEventTypeEnum  KamiPayEventType { get; set; }
    public string Payload { get; set; }
    // also: we could use this model as a generic model for all providers' webhooks
    // using the enum to identify the action. the provider will be identified according to the endpoint used
}