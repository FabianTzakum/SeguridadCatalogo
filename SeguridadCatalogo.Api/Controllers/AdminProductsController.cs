using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Dtos.Admin;
using SeguridadCatalogo.Api.Services.Admin;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/products")]
public sealed class AdminProductsController : ControllerBase
{
    private readonly IAdminProductService _productService;

    public AdminProductsController(IAdminProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AdminProductListItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<PagedResult<AdminProductListItemResponse>>>> GetProducts(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var products = await _productService.GetProductsAsync(
            search,
            page,
            pageSize,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<AdminProductListItemResponse>>.Ok(
            products,
            "Productos obtenidos correctamente."));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<AdminProductDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AdminProductDetailResponse>>> GetProduct(
        long id,
        CancellationToken cancellationToken = default)
    {
        var product = await _productService.GetProductAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound(ApiResponse<object>.Fail("Producto no encontrado."));
        }

        return Ok(ApiResponse<AdminProductDetailResponse>.Ok(
            product,
            "Producto obtenido correctamente."));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AdminProductDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AdminProductDetailResponse>>> CreateProduct(
        [FromBody] CreateUpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await _productService.CreateProductAsync(request, cancellationToken);

        return Ok(ApiResponse<AdminProductDetailResponse>.Ok(
            product,
            "Producto creado correctamente."));
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<AdminProductDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AdminProductDetailResponse>>> UpdateProduct(
        long id,
        [FromBody] CreateUpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await _productService.UpdateProductAsync(
            id,
            request,
            cancellationToken);

        if (product is null)
        {
            return NotFound(ApiResponse<object>.Fail("Producto no encontrado."));
        }

        return Ok(ApiResponse<AdminProductDetailResponse>.Ok(
            product,
            "Producto actualizado correctamente."));
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProduct(
        long id,
        CancellationToken cancellationToken = default)
    {
        var deleted = await _productService.DeleteProductAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound(ApiResponse<object>.Fail("Producto no encontrado."));
        }

        return Ok(ApiResponse<object>.Ok(
            new { id },
            "Producto eliminado correctamente."));
    }
}
