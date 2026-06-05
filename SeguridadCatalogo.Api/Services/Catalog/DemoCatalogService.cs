using SeguridadCatalogo.Api.Dtos.Catalog;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Services.Catalog;

public sealed class DemoCatalogService : ICatalogService
{
    private readonly List<ProductDetailResponse> _products =
    [
        new ProductDetailResponse
        {
            Id = 1,
            Name = "Cámara IP 4MP exterior",
            ShortName = "Cámara IP 4MP",
            Slug = "camara-ip-4mp-exterior",
            Code = "CAM-IP-4MP-EXT",
            Sku = "CAM-IP-4MP-EXT",
            Model = "SC-IP4MP-EXT",
            Brand = "Hikvision",
            BrandName = "Hikvision",
            Category = "Videovigilancia",
            CategoryName = "Videovigilancia",
            CategorySlug = "videovigilancia",
            Type = "Cámara",
            ShortDescription = "Cámara IP para vigilancia exterior con alta definición y monitoreo remoto.",
            Summary = "Cámara IP para vigilancia exterior con alta definición y monitoreo remoto.",
            Description = "Cámara IP para vigilancia exterior con visión clara, diseño resistente y administración remota.",
            Content = "Ideal para hogares, negocios, accesos, patios, estacionamientos y zonas exteriores.",
            Image = "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=80",
            Price = null,
            PriceLabel = "Cotizar",
            WarrantyMonths = 12,
            Stock = 8,
            StockQuantity = 8,
            StockStatus = "in_stock",
            Available = true,
            Featured = true,
            Tags = ["IP", "Exterior", "4MP"],
            Features = ["Alta definición", "Monitoreo móvil", "Uso exterior"],
            Applications = ["Hogar", "Negocio", "Oficina"],
            IncludedItems = ["Cámara", "Base de instalación", "Guía rápida"],
            Highlights = ["Imagen clara", "Instalación profesional", "Compatible con monitoreo móvil"],
            Gallery =
            [
                new ProductImageResponse
                {
                    Id = 1,
                    Url = "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=80",
                    Image = "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=80",
                    Alt = "Cámara de seguridad",
                    IsMain = true,
                    SortOrder = 1
                }
            ],
            Specs =
            [
                new ProductSpecResponse
                {
                    Id = 1,
                    Label = "Resolución",
                    Value = "4MP",
                    Group = "Imagen"
                },
                new ProductSpecResponse
                {
                    Id = 2,
                    Label = "Uso",
                    Value = "Exterior",
                    Group = "Instalación"
                }
            ]
        },
        new ProductDetailResponse
        {
            Id = 2,
            Name = "Kit de alarma inteligente",
            ShortName = "Kit de alarma",
            Slug = "kit-alarma-inteligente",
            Code = "ALM-KIT-SMART",
            Sku = "ALM-KIT-SMART",
            Model = "SC-ALARM-01",
            Brand = "Ajax",
            BrandName = "Ajax",
            Category = "Alarmas",
            CategoryName = "Alarmas",
            CategorySlug = "alarmas",
            Type = "Alarma",
            ShortDescription = "Sistema de alarma para hogares y negocios con sensores y alertas móviles.",
            Summary = "Sistema de alarma para hogares y negocios con sensores y alertas móviles.",
            Description = "Kit de alarma inteligente para proteger accesos, interiores y zonas sensibles.",
            Content = "Solución ideal para detectar eventos, intrusión y aperturas en zonas críticas.",
            Image = "https://images.unsplash.com/photo-1558002038-1055907df827?auto=format&fit=crop&w=900&q=80",
            Price = null,
            PriceLabel = "Cotizar",
            WarrantyMonths = 12,
            Stock = 4,
            StockQuantity = 4,
            StockStatus = "in_stock",
            Available = true,
            Featured = true,
            Tags = ["Alarma", "Sensores", "App móvil"],
            Features = ["Alertas móviles", "Sensores inalámbricos", "Instalación flexible"],
            Applications = ["Hogar", "Negocio"]
        },
        new ProductDetailResponse
        {
            Id = 3,
            Name = "Router empresarial WiFi",
            ShortName = "Router empresarial",
            Slug = "router-empresarial-wifi",
            Code = "NET-ROUTER-WIFI",
            Sku = "NET-ROUTER-WIFI",
            Model = "SC-NET-R1",
            Brand = "TP-Link",
            BrandName = "TP-Link",
            Category = "Redes",
            CategoryName = "Redes",
            CategorySlug = "redes",
            Type = "Router",
            ShortDescription = "Router para conectar equipos, cámaras y dispositivos de red en instalaciones profesionales.",
            Summary = "Router para conectar equipos, cámaras y dispositivos de red.",
            Description = "Equipo de conectividad para redes estables en hogares, oficinas y negocios.",
            Content = "Recomendado para instalaciones con cámaras, equipos de seguridad y usuarios simultáneos.",
            Image = "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?auto=format&fit=crop&w=900&q=80",
            Price = null,
            PriceLabel = "Cotizar",
            WarrantyMonths = 12,
            Stock = 10,
            StockQuantity = 10,
            StockStatus = "in_stock",
            Available = true,
            Featured = false,
            Tags = ["Redes", "WiFi", "Conectividad"],
            Features = ["Red estable", "Instalación profesional", "Compatible con cámaras IP"],
            Applications = ["Oficina", "Negocio", "Hogar"]
        }
    ];

    public Task<CatalogProductsResponse> GetProductsAsync(
        string? search,
        string? category,
        string? brand,
        string? type,
        string? sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product =>
                product.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                product.ShortDescription.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                product.Code.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(product =>
                product.CategorySlug.Equals(category, StringComparison.OrdinalIgnoreCase) ||
                product.CategoryName.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        query = sort switch
        {
            "name" => query.OrderBy(product => product.Name),
            _ => query
                .OrderByDescending(product => product.Featured)
                .ThenBy(product => product.Name)
        };

        var summaries = query
            .Select(MapSummary)
            .ToList();

        var paged = PagedResult<ProductSummaryResponse>.Create(summaries, page, pageSize);

        return Task.FromResult(CatalogProductsResponse.FromPaged(paged, BuildFilters()));
    }

    public Task<ProductDetailResponse?> GetProductBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var product = _products.FirstOrDefault(item =>
            item.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

        if (product is null)
        {
            return Task.FromResult<ProductDetailResponse?>(null);
        }

        product.RelatedProducts = _products
            .Where(item => item.Id != product.Id)
            .Take(3)
            .Select(MapSummary)
            .ToList();

        return Task.FromResult<ProductDetailResponse?>(product);
    }

    public Task<CatalogFiltersResponse> GetFiltersAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(BuildFilters());
    }

    private CatalogFiltersResponse BuildFilters()
    {
        var categories = _products
            .GroupBy(product => new { product.CategoryName, product.CategorySlug })
            .Select((group, index) => new CategoryFilterResponse
            {
                Id = index + 1,
                Name = group.Key.CategoryName,
                Slug = group.Key.CategorySlug,
                Icon = group.Key.CategorySlug switch
                {
                    "videovigilancia" => "camera",
                    "alarmas" => "siren",
                    "redes" => "wifi",
                    _ => "package"
                },
                ProductsCount = group.Count()
            })
            .ToList();

        var brands = _products
            .GroupBy(product => product.BrandName)
            .Select((group, index) => new BrandFilterResponse
            {
                Id = index + 1,
                Name = group.Key,
                Slug = group.Key.ToLowerInvariant().Replace(" ", "-"),
                ProductsCount = group.Count()
            })
            .ToList();

        var types = _products
            .GroupBy(product => product.Type)
            .Select(group => new TypeFilterResponse
            {
                Id = group.Key.ToLowerInvariant().Replace(" ", "-"),
                Label = group.Key,
                Value = group.Key
            })
            .ToList();

        return new CatalogFiltersResponse
        {
            Categories = categories,
            Brands = brands,
            Types = types
        };
    }

    private static ProductSummaryResponse MapSummary(ProductDetailResponse product)
    {
        return new ProductSummaryResponse
        {
            Id = product.Id,
            Name = product.Name,
            ShortName = product.ShortName,
            Slug = product.Slug,
            Code = product.Code,
            Sku = product.Sku,
            Model = product.Model,
            Brand = product.Brand,
            BrandName = product.BrandName,
            Category = product.Category,
            CategoryName = product.CategoryName,
            CategorySlug = product.CategorySlug,
            Type = product.Type,
            ShortDescription = product.ShortDescription,
            Summary = product.Summary,
            Description = product.Description,
            Image = product.Image,
            Price = product.Price,
            PriceLabel = product.PriceLabel,
            WarrantyMonths = product.WarrantyMonths,
            Stock = product.Stock,
            StockQuantity = product.StockQuantity,
            StockStatus = product.StockStatus,
            Available = product.Available,
            Featured = product.Featured,
            Tags = product.Tags,
            Features = product.Features,
            Applications = product.Applications
        };
    }
}
