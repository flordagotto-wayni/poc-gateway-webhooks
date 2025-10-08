using System.Net;
using System.Runtime.Serialization;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Exceptions;

[Serializable]
public class InternalServerException : CustomException
{
    public string BusinessCode { get; }
    
    public InternalServerException() : base()
    {
    }
    
    protected InternalServerException(SerializationInfo serializationInfo, StreamingContext streamingContext)
        : base(serializationInfo, streamingContext)
    {
    }
    
    public InternalServerException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        : base(message, statusCode: statusCode)
    {
    }
    
    public InternalServerException(string message)
        : base(message, statusCode: HttpStatusCode.InternalServerError)
    {
    }
}