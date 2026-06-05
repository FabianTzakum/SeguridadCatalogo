namespace SeguridadCatalogo.Api.Dtos.Catalog;

public class ProductSummaryResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string CategorySlug { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public decimal? Price { get; set; }

    public string PriceLabel { get; set; } = string.Empty;

    public int WarrantyMonths { get; set; }

    public int Stock { get; set; }

    public int StockQuantity { get; set; }

    public string StockStatus { get; set; } = string.Empty;

    public bool Available { get; set; } = true;

    public bool Featured { get; set; }

    public IReadOnlyCollection<string> Tags { get; set; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Features { get; set; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Applications { get; set; } = Array.Empty<string>();
}
