namespace SeguridadCatalogo.Api.Dtos.Contact;

public sealed class CreateContactRequestResponse
{
    public int Id { get; init; }

    public string Folio { get; init; } = string.Empty;

    public string Status { get; init; } = "new";
}
