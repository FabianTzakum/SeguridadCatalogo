using SeguridadCatalogo.Api.Dtos.Admin;

namespace SeguridadCatalogo.Api.Services.Admin;

public interface IAdminDashboardService
{
    Task<AdminDashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default);
}
