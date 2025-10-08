using Asp.Versioning;
using System.Net;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;
using Yarp.ReverseProxy.Forwarder;

namespace WebhooksGateway.Api.Controllers.V1;

[ApiVersion("1.0")]
public partial class KamiPayTransactionWebhooksController : BaseApiController
{
    private readonly IHttpForwarder _httpForwarder;
    private readonly IWebhookProcessor _webhookProcessor;
    private static readonly HttpMessageInvoker _httpClient = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false,
        AutomaticDecompression = DecompressionMethods.None,
    });
    private static readonly ForwarderRequestConfig _forwarderConfig = new()
    {
        ActivityTimeout = TimeSpan.FromSeconds(30)
    };

    public KamiPayTransactionWebhooksController(IHttpForwarder httpForwarder, IWebhookProcessor webhookProcessor)
    {
        _httpForwarder = httpForwarder;
        _webhookProcessor = webhookProcessor;
    }
    
    // now we only need an endpoint to process kamipay's webhooks for updating the status of a transaction
    // but if we need to handle other kamipay's webhooks in the future, we could create a new endpoint with a different route
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    public async Task<IActionResult> ProcessTransactionWebhook(KamiPayWebhookEvent request)
    {
        (string destinationUrl, bool success) = _webhookProcessor.ResolveTarget(request);

        if (!success) return BadRequest("No routing destination");

        var error = await _httpForwarder.SendAsync(HttpContext, destinationUrl, _httpClient, _forwarderConfig);

        return error == ForwarderError.None ? Ok() : StatusCode(502);
    }
}
