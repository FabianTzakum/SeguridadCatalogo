using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Dtos.Auth;
using SeguridadCatalogo.Api.Services.Auth;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await _authService.LoginAsync(request, cancellationToken);

        if (response is null)
        {
            return Unauthorized(ApiResponse<object>.Fail("Credenciales inválidas."));
        }

        return Ok(ApiResponse<LoginResponse>.Ok(
            response,
            "Inicio de sesión correcto."));
    }
}
