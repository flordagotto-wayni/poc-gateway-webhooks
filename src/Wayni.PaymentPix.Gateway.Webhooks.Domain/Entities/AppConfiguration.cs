namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;

public class AppConfiguration
{
    public string Version { get; set; } = null!;
    public string App { get; set; } = null!;
    public string Environment { get; set; } = null!; 
}