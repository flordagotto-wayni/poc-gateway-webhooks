namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Exceptions;

public class UnsupportedColourException : Exception
{
    public UnsupportedColourException(string code) : base($"Colour \"{code}\" is unsupported.")
    {
    }
}
