namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Configurations;

public class WebhookRoute
{
    public string EventType { get; set; }
    public string DestinationUrl { get; set; }
}

public class WebhookRoutingOptions
{
    public List<WebhookRoute> Routes { get; set; }
}
