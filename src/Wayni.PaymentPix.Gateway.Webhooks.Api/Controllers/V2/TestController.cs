using Asp.Versioning;

namespace Wayni.PaymentPix.Gateway.Webhooks.Api.Controllers.V2;

[ApiVersion("2.0")]
public partial class TestController : BaseApiController
{
    [HttpGet("test")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    public async Task<ActionResult<bool>> GetTestV2()
    {
        return BadRequest();
    }
}
