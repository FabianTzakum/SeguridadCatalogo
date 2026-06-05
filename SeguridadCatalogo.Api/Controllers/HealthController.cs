using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object>> Get()
    {
        return Ok(ApiResponse<object>.Ok(
            new
            {
                service = "SeguridadCatalogo.Api",
                status = "ok",
                serverTime = DateTime.UtcNow
            },
            "API funcionando correctamente."));
    }
}
