using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Data;
using SeguridadCatalogo.Api.Dtos.Admin;

namespace SeguridadCatalogo.Api.Services.Admin;

public sealed class AdminDashboardService : IAdminDashboardService
{
    private readonly AppDbContext _dbContext;

    public AdminDashboardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AdminDashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var totalProducts = await _dbContext.CatalogProducts
            .CountAsync(item => item.DeletedAt == null, cancellationToken);

        var activeProducts = await _dbContext.CatalogProducts
            .CountAsync(item => item.IsActive && item.DeletedAt == null, cancellationToken);

        var featuredProducts = await _dbContext.CatalogProducts
            .CountAsync(item => item.IsFeatured && item.DeletedAt == null, cancellationToken);

        var contactRequests = await _dbContext.ContactRequests
            .CountAsync(cancellationToken);

        var newContactRequests = await _dbContext.ContactRequests
            .CountAsync(item => item.Status == "new", cancellationToken);

        var testimonials = await _dbContext.Testimonials
            .CountAsync(item => item.DeletedAt == null, cancellationToken);

        var projects = await _dbContext.Projects
            .CountAsync(item => item.DeletedAt == null, cancellationToken);

        return new AdminDashboardResponse
        {
            TotalProducts = totalProducts,
            ActiveProducts = activeProducts,
            FeaturedProducts = featuredProducts,
            ContactRequests = contactRequests,
            NewContactRequests = newContactRequests,
            Testimonials = testimonials,
            Projects = projects,
            Metrics =
            [
                new AdminMetricResponse
                {
                    Label = "Productos activos",
                    Value = activeProducts.ToString(),
                    Icon = "package",
                    Tone = "primary"
                },
                new AdminMetricResponse
                {
                    Label = "Solicitudes nuevas",
                    Value = newContactRequests.ToString(),
                    Icon = "clipboard",
                    Tone = "warning"
                },
                new AdminMetricResponse
                {
                    Label = "Destacados",
                    Value = featuredProducts.ToString(),
                    Icon = "star",
                    Tone = "success"
                },
                new AdminMetricResponse
                {
                    Label = "Proyectos",
                    Value = projects.ToString(),
                    Icon = "briefcase",
                    Tone = "default"
                }
            ]
        };
    }
}
