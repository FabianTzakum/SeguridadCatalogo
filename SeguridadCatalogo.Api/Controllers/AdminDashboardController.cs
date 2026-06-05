using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Dtos.Admin;
using SeguridadCatalogo.Api.Services.Admin;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/dashboard")]
public sealed class AdminDashboardController : ControllerBase
{
    private readonly IAdminDashboardService _dashboardService;

    public AdminDashboardController(IAdminDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<AdminDashboardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AdminDashboardResponse>>> GetDashboard(
        CancellationToken cancellationToken = default)
    {
        var response = await _dashboardService.GetDashboardAsync(cancellationToken);

        return Ok(ApiResponse<AdminDashboardResponse>.Ok(
            response,
            "Dashboard obtenido correctamente."));
    }
}
