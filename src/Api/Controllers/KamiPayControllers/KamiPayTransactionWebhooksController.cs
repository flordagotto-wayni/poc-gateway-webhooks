using Asp.Versioning;
using System.Net;
using System.Net.Http;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities;
using Yarp.ReverseProxy.Forwarder;

namespace WebhooksGateway.Api.Controllers.V1;

[ApiVersion("1.0")]
public partial class KamiPayTransactionWebhooksController : BaseApiController
{
    private readonly HttpClient _httpClient;
    private readonly IWebhookProcessor _webhookProcessor;

    public KamiPayTransactionWebhooksController(IHttpClientFactory httpClientFactory, IWebhookProcessor webhookProcessor)
    {
        _httpClient = httpClientFactory.CreateClient();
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

        var response = await _httpClient.PostAsJsonAsync(destinationUrl, request);

        if (response.IsSuccessStatusCode)
            return Ok();

        var errorContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Error reenviando webhook: {errorContent}");

        return StatusCode((int)response.StatusCode, errorContent);
    }
}
