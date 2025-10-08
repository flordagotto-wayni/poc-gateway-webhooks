using Asp.Versioning;

namespace Wayni.PaymentPix.Gateway.Webhooks.Api.Controllers.V1;

[ApiVersion("1.0")]
public partial class TestController : BaseApiController
{
    [HttpGet("test")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    public async Task<ActionResult<bool>> GetTestV1()
    {
        return Ok();
    }
}
