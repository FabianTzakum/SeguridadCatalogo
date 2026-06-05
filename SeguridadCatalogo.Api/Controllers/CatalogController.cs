using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Dtos.Catalog;
using SeguridadCatalogo.Api.Services.Catalog;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("products")]
    [ProducesResponseType(typeof(ApiResponse<CatalogProductsResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CatalogProductsResponse>>> GetProducts(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] string? brand,
        [FromQuery] string? type,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 8,
        CancellationToken cancellationToken = default)
    {
        var response = await _catalogService.GetProductsAsync(
            search,
            category,
            brand,
            type,
            sort,
            page,
            pageSize,
            cancellationToken);

        return Ok(ApiResponse<CatalogProductsResponse>.Ok(
            response,
            "Productos obtenidos correctamente."));
    }

    [HttpGet("products/{slug}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailResponse>>> GetProductBySlug(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var product = await _catalogService.GetProductBySlugAsync(slug, cancellationToken);

        if (product is null)
        {
            return NotFound(ApiResponse<object>.Fail("Producto no encontrado."));
        }

        return Ok(ApiResponse<ProductDetailResponse>.Ok(
            product,
            "Producto obtenido correctamente."));
    }

    [HttpGet("filters")]
    [ProducesResponseType(typeof(ApiResponse<CatalogFiltersResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CatalogFiltersResponse>>> GetFilters(
        CancellationToken cancellationToken = default)
    {
        var filters = await _catalogService.GetFiltersAsync(cancellationToken);

        return Ok(ApiResponse<CatalogFiltersResponse>.Ok(
            filters,
            "Filtros obtenidos correctamente."));
    }
}
