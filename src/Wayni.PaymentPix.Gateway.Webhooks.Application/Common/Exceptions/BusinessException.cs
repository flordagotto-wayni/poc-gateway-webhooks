namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Exceptions;

/// <summary>
/// Representa una excepción de regla/validación de negocio
/// </summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }
}
