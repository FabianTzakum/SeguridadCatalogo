using SeguridadCatalogo.Api.Dtos.Catalog;

namespace SeguridadCatalogo.Api.Services.Catalog;

public interface ICatalogService
{
    Task<CatalogProductsResponse> GetProductsAsync(
        string? search,
        string? category,
        string? brand,
        string? type,
        string? sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<ProductDetailResponse?> GetProductBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<CatalogFiltersResponse> GetFiltersAsync(CancellationToken cancellationToken = default);
}
