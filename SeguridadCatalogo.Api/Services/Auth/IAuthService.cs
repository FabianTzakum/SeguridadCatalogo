using SeguridadCatalogo.Api.Dtos.Auth;

namespace SeguridadCatalogo.Api.Services.Auth;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
