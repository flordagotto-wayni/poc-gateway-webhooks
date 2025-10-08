using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Handlers;

public class KamiPayWebhookProcessor : IWebhookProcessor
{
    private readonly ILogger<KamiPayWebhookProcessor> _logger;
    private readonly WebhookRoutingOptions _routingOptions;

    public KamiPayWebhookProcessor(ILogger<KamiPayWebhookProcessor> logger, IOptions<WebhookRoutingOptions> routingOptions)
    {
        _logger = logger;
        _routingOptions = routingOptions.Value;
    }

    public (string destination, bool success) ResolveTarget(KamiPayWebhookEvent webhook)
    {
        var eventType = webhook.KamiPayEventType.ToString();

        var route = _routingOptions.Routes
            .FirstOrDefault(r => r.EventType.Equals(eventType, StringComparison.OrdinalIgnoreCase));

        if (route is null)
        {
            _logger.LogWarning("No destination configured for event type: {EventType}", eventType);
            return (null!, false);
        }

        return (route.DestinationUrl, true);
    }
}