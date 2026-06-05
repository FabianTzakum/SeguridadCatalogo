using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Data;
using SeguridadCatalogo.Api.Dtos.Auth;

namespace SeguridadCatalogo.Api.Services.Auth;

public sealed class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(AppDbContext dbContext, IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Email.ToLower() == email, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var passwordIsValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);

        if (!passwordIsValid)
        {
            return null;
        }

        return _jwtTokenService.CreateToken(user);
    }
}
