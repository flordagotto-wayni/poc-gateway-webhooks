namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

public interface IWebhookForwardingService
{
    (string destination, bool success) ResolveTarget(string eventType);
}