using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Dtos.Site;
using SeguridadCatalogo.Api.Services.Site;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Route("api/site")]
public sealed class SiteController : ControllerBase
{
    private readonly ISiteService _siteService;

    public SiteController(ISiteService siteService)
    {
        _siteService = siteService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<SiteSettingsResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SiteSettingsResponse>>> Get(
        CancellationToken cancellationToken = default)
    {
        var settings = await _siteService.GetPublicSettingsAsync(cancellationToken);

        return Ok(ApiResponse<SiteSettingsResponse>.Ok(
            settings,
            "Configuración pública obtenida correctamente."));
    }
}
