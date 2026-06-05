using SeguridadCatalogo.Api.Dtos.Admin;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Services.Admin;

public interface IAdminProductService
{
    Task<PagedResult<AdminProductListItemResponse>> GetProductsAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<AdminProductDetailResponse?> GetProductAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<AdminProductDetailResponse> CreateProductAsync(
        CreateUpdateProductRequest request,
        CancellationToken cancellationToken = default);

    Task<AdminProductDetailResponse?> UpdateProductAsync(
        long id,
        CreateUpdateProductRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteProductAsync(
        long id,
        CancellationToken cancellationToken = default);
}
