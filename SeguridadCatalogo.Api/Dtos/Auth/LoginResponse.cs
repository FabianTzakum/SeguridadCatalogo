namespace SeguridadCatalogo.Api.Dtos.Auth;

public sealed class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public int ExpiresIn { get; set; }

    public AuthUserResponse User { get; set; } = new();
}
