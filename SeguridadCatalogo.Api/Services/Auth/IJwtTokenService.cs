using SeguridadCatalogo.Api.Dtos.Auth;
using SeguridadCatalogo.Api.Entities.Users;

namespace SeguridadCatalogo.Api.Services.Auth;

public interface IJwtTokenService
{
    LoginResponse CreateToken(AppUser user);
}
