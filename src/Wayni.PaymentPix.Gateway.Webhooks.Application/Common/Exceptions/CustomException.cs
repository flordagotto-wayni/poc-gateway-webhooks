using System.Net;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Exceptions;

public class CustomException : Exception
{
    public List<string>? ErrorMessages { get; }

    public HttpStatusCode StatusCode { get; }

    public CustomException()
    {
        
    }
    
    public CustomException(string message, Exception inner) : base(message, inner)
    {
    }
    
    public CustomException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : base(message)
    {
    }
    
    public CustomException(string message, string? errors = default, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : base(message)
    {
        ErrorMessages = new List<string> { errors! };
        StatusCode = statusCode;
    }

    public CustomException(string message, List<string>? errors = default, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : base(message)
    {
        ErrorMessages = errors;
        StatusCode = statusCode;
    }
    
    protected CustomException(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext)
        : base(serializationInfo, streamingContext)
    {
    }
}