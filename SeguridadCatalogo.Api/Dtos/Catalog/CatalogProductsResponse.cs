using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Dtos.Catalog;

public sealed class CatalogProductsResponse
{
    public IReadOnlyCollection<ProductSummaryResponse> Items { get; init; } = Array.Empty<ProductSummaryResponse>();

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalItems { get; init; }

    public int TotalPages { get; init; }

    public CatalogFiltersResponse Filters { get; init; } = new();

    public static CatalogProductsResponse FromPaged(
        PagedResult<ProductSummaryResponse> paged,
        CatalogFiltersResponse filters)
    {
        return new CatalogProductsResponse
        {
            Items = paged.Items,
            Page = paged.Page,
            PageSize = paged.PageSize,
            TotalItems = paged.TotalItems,
            TotalPages = paged.TotalPages,
            Filters = filters
        };
    }
}
