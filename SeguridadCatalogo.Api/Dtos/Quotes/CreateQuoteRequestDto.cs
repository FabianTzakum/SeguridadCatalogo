using System.ComponentModel.DataAnnotations;

namespace SeguridadCatalogo.Api.Dtos.Quotes;

public sealed class CreateQuoteRequestDto
{
    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(40)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(180)]
    public string Company { get; set; } = string.Empty;

    [MaxLength(160)]
    public string ProjectType { get; set; } = string.Empty;

    [MaxLength(160)]
    public string BudgetRange { get; set; } = string.Empty;

    [MaxLength(180)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;

    public IReadOnlyCollection<QuoteProductDto> Products { get; set; } = Array.Empty<QuoteProductDto>();

    [MaxLength(80)]
    public string Source { get; set; } = "website";
}

public sealed class QuoteProductDto
{
    public long? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;
}
