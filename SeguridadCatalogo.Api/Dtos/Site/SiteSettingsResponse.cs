namespace SeguridadCatalogo.Api.Dtos.Site;

public sealed class SiteSettingsResponse
{
    public CompanyDto Company { get; init; } = new();

    public BrandingDto Branding { get; init; } = new();

    public ContactDto Contact { get; init; } = new();

    public SocialDto Social { get; init; } = new();

    public SeoDto Seo { get; init; } = new();

    public Dictionary<string, string> Settings { get; init; } = new();
}

public sealed class CompanyDto
{
    public string Name { get; init; } = "SeguridadCatalogo";

    public string Tagline { get; init; } = "Soluciones profesionales de seguridad";

    public string Description { get; init; } = "Catálogo profesional de soluciones de seguridad, videovigilancia, control de acceso y energía inteligente.";

    public string Phone { get; init; } = "+52 999 000 0000";

    public string Email { get; init; } = "contacto@seguridadcatalogo.com";

    public string Address { get; init; } = "Mérida, Yucatán, México";
}

public sealed class BrandingDto
{
    public string LogoUrl { get; init; } = "";

    public string DarkLogoUrl { get; init; } = "";

    public string FaviconUrl { get; init; } = "";

    public string PrimaryColor { get; init; } = "#101828";

    public string AccentColor { get; init; } = "#b42318";
}

public sealed class ContactDto
{
    public string Phone { get; init; } = "+52 999 000 0000";

    public string Email { get; init; } = "contacto@seguridadcatalogo.com";

    public string Address { get; init; } = "Mérida, Yucatán, México";

    public string WhatsappNumber { get; init; } = "529990000000";

    public string WhatsappMessage { get; init; } = "Hola, quiero solicitar información sobre sus soluciones de seguridad.";

    public string WhatsappUrl { get; init; } = "";
}

public sealed class SocialDto
{
    public string Facebook { get; init; } = "";

    public string Instagram { get; init; } = "";

    public string Linkedin { get; init; } = "";

    public string Youtube { get; init; } = "";

    public string Tiktok { get; init; } = "";
}

public sealed class SeoDto
{
    public string Title { get; init; } = "SeguridadCatalogo";

    public string Description { get; init; } = "Catálogo profesional de soluciones de seguridad, videovigilancia, control de acceso y energía inteligente.";

    public string Image { get; init; } = "";
}
