namespace SeguridadCatalogo.Api.Services.Home;

public interface IHomeService
{
    Task<object> GetHomeAsync(CancellationToken cancellationToken = default);
}
