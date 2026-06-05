namespace SeguridadCatalogo.Api.Dtos.Admin;

public class AdminProductListItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsFeatured { get; set; }

    public int StockQuantity { get; set; }

    public string StockStatus { get; set; } = string.Empty;

    public DateTime? UpdatedAt { get; set; }
}
