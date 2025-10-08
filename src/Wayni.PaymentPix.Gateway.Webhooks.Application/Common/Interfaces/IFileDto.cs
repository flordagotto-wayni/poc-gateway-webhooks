namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

public interface IFileDto
{
    byte[] Stream { get; }
    string Name { get; }
    string ContentType { get; }
}