using Microsoft.AspNetCore.Mvc;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            service = "Tickets.Api",
            timestampUtc = DateTimeOffset.UtcNow
        });
    }
}
