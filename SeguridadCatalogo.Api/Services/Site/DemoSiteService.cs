using SeguridadCatalogo.Api.Dtos.Site;

namespace SeguridadCatalogo.Api.Services.Site;

public sealed class DemoSiteService : ISiteService
{
    public Task<SiteSettingsResponse> GetPublicSettingsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new SiteSettingsResponse());
    }
}
