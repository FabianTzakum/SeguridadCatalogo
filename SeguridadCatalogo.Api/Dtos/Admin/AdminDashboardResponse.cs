namespace SeguridadCatalogo.Api.Dtos.Admin;

public sealed class AdminDashboardResponse
{
    public int TotalProducts { get; set; }

    public int ActiveProducts { get; set; }

    public int FeaturedProducts { get; set; }

    public int ContactRequests { get; set; }

    public int NewContactRequests { get; set; }

    public int Testimonials { get; set; }

    public int Projects { get; set; }

    public IReadOnlyCollection<AdminMetricResponse> Metrics { get; set; } = Array.Empty<AdminMetricResponse>();
}

public sealed class AdminMetricResponse
{
    public string Label { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public string Icon { get; set; } = "chart";

    public string Tone { get; set; } = "default";
}
