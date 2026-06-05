namespace SeguridadCatalogo.Api.Services.Home;

public sealed class DemoHomeService : IHomeService
{
    public Task<object> GetHomeAsync(CancellationToken cancellationToken = default)
    {
        object response = new
        {
            hero = new
            {
                title = "SeguridadCatalogo"
            }
        };

        return Task.FromResult(response);
    }
}
