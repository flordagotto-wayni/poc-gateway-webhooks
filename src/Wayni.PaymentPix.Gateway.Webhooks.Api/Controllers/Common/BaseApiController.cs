using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Wayni.PaymentPix.Gateway.Webhooks.Api.Controllers.Common;

/// <summary>
/// Abstract BaseApi Controller Class
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}