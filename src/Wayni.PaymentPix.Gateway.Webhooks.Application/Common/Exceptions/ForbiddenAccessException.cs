using System.Net;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Exceptions;

public class ForbiddenAccessException : CustomException
{
    public ForbiddenAccessException(string message) : base(message, HttpStatusCode.Forbidden)
    {
    }
}
