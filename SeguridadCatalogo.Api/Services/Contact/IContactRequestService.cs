using SeguridadCatalogo.Api.Dtos.Contact;

namespace SeguridadCatalogo.Api.Services.Contact;

public interface IContactRequestService
{
    Task<CreateContactRequestResponse> CreateAsync(
        CreateContactRequestDto request,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default);
}
