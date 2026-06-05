using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Data;
using SeguridadCatalogo.Api.Dtos.Catalog;
using SeguridadCatalogo.Api.Entities.Catalog;
using SeguridadCatalogo.Api.Support.Json;

namespace SeguridadCatalogo.Api.Services.Catalog;

public sealed class DatabaseCatalogService : ICatalogService
{
    private readonly AppDbContext _dbContext;

    public DatabaseCatalogService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CatalogProductsResponse> GetProductsAsync(
        string? search,
        string? category,
        string? brand,
        string? type,
        string? sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(page, 1);
        var safePageSize = Math.Clamp(pageSize, 1, 60);

        var query = _dbContext.CatalogProducts
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Brand)
            .Include(product => product.ProductType)
            .Include(product => product.Images)
            .Where(product => product.IsActive && product.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product =>
                product.Name.Contains(search) ||
                (product.ShortName != null && product.ShortName.Contains(search)) ||
                (product.Sku != null && product.Sku.Contains(search)) ||
                (product.Model != null && product.Model.Contains(search)) ||
                (product.ShortDescription != null && product.ShortDescription.Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(product =>
                product.Category != null &&
                (product.Category.Slug == category || product.Category.Name == category));
        }

        if (!string.IsNullOrWhiteSpace(brand))
        {
            query = query.Where(product =>
                product.Brand != null &&
                (product.Brand.Slug == brand || product.Brand.Name == brand));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(product =>
                product.ProductType != null &&
                (product.ProductType.Slug == type || product.ProductType.Name == type));
        }

        query = sort switch
        {
            "name" => query.OrderBy(product => product.Name),
            "price_asc" => query.OrderBy(product => product.Price ?? 0),
            "price_desc" => query.OrderByDescending(product => product.Price ?? 0),
            "featured" => query
                .OrderByDescending(product => product.IsFeatured)
                .ThenBy(product => product.SortOrder)
                .ThenBy(product => product.Name),
            _ => query
                .OrderByDescending(product => product.IsFeatured)
                .ThenBy(product => product.SortOrder)
                .ThenBy(product => product.Name)
        };

        var totalItems = await query.CountAsync(cancellationToken);

        var products = await query
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalItems / (double)safePageSize);

        return new CatalogProductsResponse
        {
            Items = products.Select(MapSummary).ToList(),
            Page = safePage,
            PageSize = safePageSize,
            TotalItems = totalItems,
            TotalPages = Math.Max(totalPages, 1),
            Filters = await GetFiltersAsync(cancellationToken)
        };
    }

    public async Task<ProductDetailResponse?> GetProductBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.CatalogProducts
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Brand)
            .Include(item => item.ProductType)
            .Include(item => item.Images)
            .Include(item => item.Documents)
            .Include(item => item.Sections)
            .FirstOrDefaultAsync(
                item => item.Slug == slug && item.IsActive && item.DeletedAt == null,
                cancellationToken);

        if (product is null)
        {
            return null;
        }

        var relatedProducts = await _dbContext.CatalogProducts
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Brand)
            .Include(item => item.ProductType)
            .Include(item => item.Images)
            .Where(item =>
                item.Id != product.Id &&
                item.IsActive &&
                item.DeletedAt == null &&
                item.CatalogCategoryId == product.CatalogCategoryId)
            .OrderByDescending(item => item.IsFeatured)
            .ThenBy(item => item.SortOrder)
            .Take(4)
            .ToListAsync(cancellationToken);

        return MapDetail(product, relatedProducts);
    }

    public async Task<CatalogFiltersResponse> GetFiltersAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _dbContext.CatalogCategories
            .AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Name)
            .Select(item => new CategoryFilterResponse
            {
                Id = (int)item.Id,
                Name = item.Name,
                Slug = item.Slug,
                Icon = item.Icon ?? "package",
                ProductsCount = item.Products.Count(product => product.IsActive && product.DeletedAt == null)
            })
            .ToListAsync(cancellationToken);

        var brands = await _dbContext.CatalogBrands
            .AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Name)
            .Select(item => new BrandFilterResponse
            {
                Id = (int)item.Id,
                Name = item.Name,
                Slug = item.Slug,
                Logo = item.LogoUrl ?? "",
                ProductsCount = item.Products.Count(product => product.IsActive && product.DeletedAt == null)
            })
            .ToListAsync(cancellationToken);

        var types = await _dbContext.CatalogProductTypes
            .AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Name)
            .Select(item => new TypeFilterResponse
            {
                Id = item.Slug,
                Label = item.Name,
                Value = item.Slug
            })
            .ToListAsync(cancellationToken);

        return new CatalogFiltersResponse
        {
            Categories = categories,
            Brands = brands,
            Types = types
        };
    }

    private static ProductSummaryResponse MapSummary(CatalogProduct product)
    {
        var image = GetMainImage(product);

        var features = CatalogJsonReader.ReadStringArray(product.FeaturesJson);
        var applications = CatalogJsonReader.ReadStringArray(product.ApplicationsJson);

        return new ProductSummaryResponse
        {
            Id = (int)product.Id,
            Name = product.Name,
            ShortName = product.ShortName ?? product.Name,
            Slug = product.Slug,
            Code = product.Sku ?? "",
            Sku = product.Sku ?? "",
            Model = product.Model ?? "",
            Brand = product.Brand?.Name ?? "",
            BrandName = product.Brand?.Name ?? "",
            Category = product.Category?.Name ?? "",
            CategoryName = product.Category?.Name ?? "",
            CategorySlug = product.Category?.Slug ?? "",
            Type = product.ProductType?.Name ?? "",
            ShortDescription = product.ShortDescription ?? "",
            Summary = product.ShortDescription ?? "",
            Description = product.Description ?? "",
            Image = image,
            Price = product.Price,
            PriceLabel = product.Price.HasValue && product.Price.Value > 0 ? "" : "Cotizar",
            WarrantyMonths = product.WarrantyMonths ?? 0,
            Stock = product.StockQuantity,
            StockQuantity = product.StockQuantity,
            StockStatus = product.StockStatus,
            Available = product.IsActive,
            Featured = product.IsFeatured,
            Tags = features.Take(4).ToList(),
            Features = features,
            Applications = applications
        };
    }

    private static ProductDetailResponse MapDetail(
        CatalogProduct product,
        IReadOnlyCollection<CatalogProduct> relatedProducts)
    {
        var summary = MapSummary(product);

        var specs = CatalogJsonReader.ReadSpecs(product.TechnicalSpecsJson)
            .Concat(CatalogJsonReader.ReadSpecs(product.QuickSpecsJson))
            .ToList();

        var gallery = product.Images
            .OrderBy(image => image.SortOrder)
            .Select(image => new ProductImageResponse
            {
                Id = (int)image.Id,
                Url = image.Url,
                Image = image.Url,
                Alt = image.Alt ?? product.Name,
                IsMain = image.Role == "main",
                SortOrder = image.SortOrder
            })
            .ToList();

        return new ProductDetailResponse
        {
            Id = summary.Id,
            Name = summary.Name,
            ShortName = summary.ShortName,
            Slug = summary.Slug,
            Code = summary.Code,
            Sku = summary.Sku,
            Model = summary.Model,
            Brand = summary.Brand,
            BrandName = summary.BrandName,
            Category = summary.Category,
            CategoryName = summary.CategoryName,
            CategorySlug = summary.CategorySlug,
            Type = summary.Type,
            ShortDescription = summary.ShortDescription,
            Summary = summary.Summary,
            Description = summary.Description,
            Image = summary.Image,
            Price = summary.Price,
            PriceLabel = summary.PriceLabel,
            WarrantyMonths = summary.WarrantyMonths,
            Stock = summary.Stock,
            StockQuantity = summary.StockQuantity,
            StockStatus = summary.StockStatus,
            Available = summary.Available,
            Featured = summary.Featured,
            Tags = summary.Tags,
            Features = summary.Features,
            Applications = summary.Applications,
            Content = product.Description ?? product.ShortDescription ?? "",
            TechnicalDescription = product.Description ?? "",
            Gallery = gallery,
            Images = gallery,
            Specs = specs,
            Documents = product.Documents
                .OrderBy(document => document.SortOrder)
                .Select(document => new ProductDocumentResponse
                {
                    Id = (int)document.Id,
                    Title = document.Title,
                    Url = document.Url,
                    Type = document.Type,
                    Size = ""
                })
                .ToList(),
            RelatedProducts = relatedProducts.Select(MapSummary).ToList(),
            IncludedItems = CatalogJsonReader.ReadStringArray(product.IncludesJson),
            Highlights = CatalogJsonReader.ReadStringArray(product.FeaturesJson)
        };
    }

    private static string GetMainImage(CatalogProduct product)
    {
        if (!string.IsNullOrWhiteSpace(product.MainImageUrl))
        {
            return product.MainImageUrl;
        }

        return product.Images
            .OrderByDescending(image => image.Role == "main")
            .ThenBy(image => image.SortOrder)
            .Select(image => image.Url)
            .FirstOrDefault() ?? "";
    }
}
