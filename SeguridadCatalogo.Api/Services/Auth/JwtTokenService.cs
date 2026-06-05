using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SeguridadCatalogo.Api.Dtos.Auth;
using SeguridadCatalogo.Api.Entities.Users;

namespace SeguridadCatalogo.Api.Services.Auth;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public LoginResponse CreateToken(AppUser user)
    {
        var issuer = _configuration["Jwt:Issuer"] ?? "SeguridadCatalogo.Api";
        var audience = _configuration["Jwt:Audience"] ?? "SeguridadCatalogo.Client";
        var secret = _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret no configurado.");
        var expirationMinutes = _configuration.GetValue<int>("Jwt:ExpirationMinutes", 120);

        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User"),
            new("is_admin", user.IsAdmin ? "true" : "false")
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new LoginResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            TokenType = "Bearer",
            ExpiresIn = expirationMinutes * 60,
            User = new AuthUserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsAdmin = user.IsAdmin
            }
        };
    }
}
