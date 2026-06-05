using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Data;
using SeguridadCatalogo.Api.Dtos.Admin;
using SeguridadCatalogo.Api.Entities.Catalog;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Services.Admin;

public sealed class AdminProductService : IAdminProductService
{
    private readonly AppDbContext _dbContext;

    public AdminProductService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<AdminProductListItemResponse>> GetProductsAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CatalogProducts
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Brand)
            .Where(item => item.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(item =>
                item.Name.Contains(search) ||
                (item.Sku != null && item.Sku.Contains(search)) ||
                (item.Model != null && item.Model.Contains(search)));
        }

        var items = await query
            .OrderByDescending(item => item.UpdatedAt)
            .ThenBy(item => item.Name)
            .Select(item => new AdminProductListItemResponse
            {
                Id = item.Id,
                Name = item.Name,
                Slug = item.Slug,
                Sku = item.Sku ?? "",
                CategoryName = item.Category != null ? item.Category.Name : "",
                BrandName = item.Brand != null ? item.Brand.Name : "",
                Image = item.MainImageUrl ?? "",
                IsActive = item.IsActive,
                IsFeatured = item.IsFeatured,
                StockQuantity = item.StockQuantity,
                StockStatus = item.StockStatus,
                UpdatedAt = item.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return PagedResult<AdminProductListItemResponse>.Create(items, page, pageSize);
    }

    public async Task<AdminProductDetailResponse?> GetProductAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.CatalogProducts
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Brand)
            .FirstOrDefaultAsync(item => item.Id == id && item.DeletedAt == null, cancellationToken);

        return product is null ? null : MapDetail(product);
    }

    public async Task<AdminProductDetailResponse> CreateProductAsync(
        CreateUpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var product = new CatalogProduct
        {
            CatalogCategoryId = request.CatalogCategoryId,
            CatalogBrandId = request.CatalogBrandId,
            CatalogProductTypeId = request.CatalogProductTypeId,
            Name = request.Name.Trim(),
            ShortName = string.IsNullOrWhiteSpace(request.ShortName)
                ? request.Name.Trim()
                : request.ShortName.Trim(),
            Slug = NormalizeSlug(request.Slug, request.Name),
            Sku = request.Sku.Trim(),
            Model = request.Model.Trim(),
            Badge = request.Badge.Trim(),
            Status = "published",
            ShortDescription = request.ShortDescription.Trim(),
            Description = request.Description.Trim(),
            MainImageUrl = request.MainImageUrl.Trim(),
            WarrantyMonths = request.WarrantyMonths,
            Price = request.Price,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            StockQuantity = request.StockQuantity,
            StockStatus = request.StockStatus.Trim(),
            FeaturesJson = EnsureJsonArray(request.FeaturesJson),
            ApplicationsJson = EnsureJsonArray(request.ApplicationsJson),
            IncludesJson = EnsureJsonArray(request.IncludesJson),
            QuickSpecsJson = EnsureJsonArray(request.QuickSpecsJson),
            TechnicalSpecsJson = EnsureJsonArray(request.TechnicalSpecsJson),
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            SortOrder = request.SortOrder,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.CatalogProducts.Add(product);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetProductAsync(product.Id, cancellationToken)
            ?? MapDetail(product);
    }

    public async Task<AdminProductDetailResponse?> UpdateProductAsync(
        long id,
        CreateUpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.CatalogProducts
            .FirstOrDefaultAsync(item => item.Id == id && item.DeletedAt == null, cancellationToken);

        if (product is null)
        {
            return null;
        }

        product.CatalogCategoryId = request.CatalogCategoryId;
        product.CatalogBrandId = request.CatalogBrandId;
        product.CatalogProductTypeId = request.CatalogProductTypeId;
        product.Name = request.Name.Trim();
        product.ShortName = string.IsNullOrWhiteSpace(request.ShortName)
            ? request.Name.Trim()
            : request.ShortName.Trim();
        product.Slug = NormalizeSlug(request.Slug, request.Name);
        product.Sku = request.Sku.Trim();
        product.Model = request.Model.Trim();
        product.Badge = request.Badge.Trim();
        product.ShortDescription = request.ShortDescription.Trim();
        product.Description = request.Description.Trim();
        product.MainImageUrl = request.MainImageUrl.Trim();
        product.WarrantyMonths = request.WarrantyMonths;
        product.Price = request.Price;
        product.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim();
        product.StockQuantity = request.StockQuantity;
        product.StockStatus = request.StockStatus.Trim();
        product.FeaturesJson = EnsureJsonArray(request.FeaturesJson);
        product.ApplicationsJson = EnsureJsonArray(request.ApplicationsJson);
        product.IncludesJson = EnsureJsonArray(request.IncludesJson);
        product.QuickSpecsJson = EnsureJsonArray(request.QuickSpecsJson);
        product.TechnicalSpecsJson = EnsureJsonArray(request.TechnicalSpecsJson);
        product.IsFeatured = request.IsFeatured;
        product.IsActive = request.IsActive;
        product.SortOrder = request.SortOrder;
        product.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetProductAsync(product.Id, cancellationToken);
    }

    public async Task<bool> DeleteProductAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.CatalogProducts
            .FirstOrDefaultAsync(item => item.Id == id && item.DeletedAt == null, cancellationToken);

        if (product is null)
        {
            return false;
        }

        product.IsActive = false;
        product.DeletedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static AdminProductDetailResponse MapDetail(CatalogProduct product)
    {
        return new AdminProductDetailResponse
        {
            Id = product.Id,
            CatalogCategoryId = product.CatalogCategoryId,
            CatalogBrandId = product.CatalogBrandId,
            CatalogProductTypeId = product.CatalogProductTypeId,
            Name = product.Name,
            ShortName = product.ShortName ?? "",
            Slug = product.Slug,
            Sku = product.Sku ?? "",
            Model = product.Model ?? "",
            Badge = product.Badge ?? "",
            CategoryName = product.Category?.Name ?? "",
            BrandName = product.Brand?.Name ?? "",
            Image = product.MainImageUrl ?? "",
            ShortDescription = product.ShortDescription ?? "",
            Description = product.Description ?? "",
            MainImageUrl = product.MainImageUrl ?? "",
            WarrantyMonths = product.WarrantyMonths,
            Price = product.Price,
            Currency = product.Currency,
            StockQuantity = product.StockQuantity,
            StockStatus = product.StockStatus,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            FeaturesJson = product.FeaturesJson ?? "[]",
            ApplicationsJson = product.ApplicationsJson ?? "[]",
            IncludesJson = product.IncludesJson ?? "[]",
            QuickSpecsJson = product.QuickSpecsJson ?? "[]",
            TechnicalSpecsJson = product.TechnicalSpecsJson ?? "[]",
            SortOrder = product.SortOrder,
            UpdatedAt = product.UpdatedAt
        };
    }

    private static string NormalizeSlug(string slug, string fallback)
    {
        var source = string.IsNullOrWhiteSpace(slug) ? fallback : slug;

        return source
            .Trim()
            .ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("--", "-");
    }

    private static string EnsureJsonArray(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "[]" : value.Trim();
    }
}
