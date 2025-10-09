using Asp.Versioning;
using MediatR;
using System.Net;
using System.Net.Http;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Handlers;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;
using Yarp.ReverseProxy.Forwarder;

namespace WebhooksGateway.Api.Controllers.V1;

[ApiVersion("1.0")]
public partial class KamiPayTransactionWebhooksController : BaseApiController
{
    private readonly ILogger<WebhookForwardingService> _logger;
    private readonly IHttpForwarder _forwarder;
    private readonly HttpMessageInvoker _httpInvoker;
    private readonly ForwarderRequestConfig _forwarderConfig;
    private readonly IWebhookForwardingService _webhookProcessor;

    public KamiPayTransactionWebhooksController(
       ILogger<WebhookForwardingService> logger,
       IHttpForwarder forwarder,
       HttpMessageInvoker httpInvoker,
       IWebhookForwardingService webhookProcessor)
    {
        _logger = logger;
        _forwarder = forwarder;
        _httpInvoker = httpInvoker;
        _webhookProcessor = webhookProcessor;

        _forwarderConfig = new ForwarderRequestConfig
        {
            ActivityTimeout = TimeSpan.FromSeconds(100)
        };
    }

    // now we only need an endpoint to process kamipay's webhooks for updating the status of a transaction
    // but if we need to handle other kamipay's webhooks in the future, we could create a new endpoint with a different route
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    public async Task<IActionResult> ProcessTransactionWebhook([FromBody] WebhookEvent? _ = null)
    {
        (string destinationUrl, bool success) = _webhookProcessor.ResolveTarget(EventTypeEnum.KamiPayTransactionUpdate.ToString());

        if (!success) return BadRequest("No routing destination");
        var webhookForwarded = await ForwardWebhook(destinationUrl);
        return webhookForwarded ? Ok() : StatusCode(502, "Failed to forward webhook");
    }

    private async Task<bool> ForwardWebhook(string destinationUrl)
    {
        var error = await _forwarder.SendAsync(HttpContext, destinationUrl, _httpInvoker, _forwarderConfig);
        if (error == ForwarderError.None)
            return true;

        _logger.LogWarning("Error reenviando webhook via YARP: {Error}", error);
        return false;
    }
}
