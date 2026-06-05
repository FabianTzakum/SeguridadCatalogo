using System.Text.Json;
using SeguridadCatalogo.Api.Data;
using SeguridadCatalogo.Api.Dtos.Contact;
using SeguridadCatalogo.Api.Entities.Communication;

namespace SeguridadCatalogo.Api.Services.Contact;

public sealed class DatabaseContactRequestService : IContactRequestService
{
    private readonly AppDbContext _dbContext;

    public DatabaseContactRequestService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CreateContactRequestResponse> CreateAsync(
        CreateContactRequestDto request,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var contactRequest = new ContactRequest
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            Type = string.IsNullOrWhiteSpace(request.ServiceType)
                ? "general"
                : request.ServiceType.Trim(),
            TypeLabel = string.IsNullOrWhiteSpace(request.Subject)
                ? "Solicitud de información"
                : request.Subject.Trim(),
            Message = request.Message.Trim(),
            Status = "new",
            Source = string.IsNullOrWhiteSpace(request.Source)
                ? "website"
                : request.Source.Trim(),
            IpAddress = ipAddress,
            UserAgent = userAgent,
            MetadataJson = JsonSerializer.Serialize(new
            {
                company = request.Company,
                subject = request.Subject,
                serviceType = request.ServiceType
            }),
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.ContactRequests.Add(contactRequest);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreateContactRequestResponse
        {
            Id = (int)contactRequest.Id,
            Folio = $"SC-{now:yyyy}-{contactRequest.Id:0000}",
            Status = contactRequest.Status
        };
    }
}
