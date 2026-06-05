using SeguridadCatalogo.Api.Dtos.Site;

namespace SeguridadCatalogo.Api.Services.Site;

public interface ISiteService
{
    Task<SiteSettingsResponse> GetPublicSettingsAsync(CancellationToken cancellationToken = default);
}
