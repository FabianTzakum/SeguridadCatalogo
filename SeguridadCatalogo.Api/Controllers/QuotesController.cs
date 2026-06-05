using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Data;
using SeguridadCatalogo.Api.Dtos.Contact;
using SeguridadCatalogo.Api.Dtos.Quotes;
using SeguridadCatalogo.Api.Entities.Communication;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Route("api/quotes")]
public sealed class QuotesController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public QuotesController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateContactRequestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CreateContactRequestResponse>>> Create(
        [FromBody] CreateQuoteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var message = string.IsNullOrWhiteSpace(request.Message)
            ? "Solicitud de cotización enviada desde el sitio web."
            : request.Message.Trim();

        var contactRequest = new ContactRequest
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            Type = "quote",
            TypeLabel = "Solicitud de cotización",
            Message = message,
            Status = "new",
            Source = string.IsNullOrWhiteSpace(request.Source)
                ? "website"
                : request.Source.Trim(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers.UserAgent.ToString(),
            MetadataJson = JsonSerializer.Serialize(new
            {
                company = request.Company,
                projectType = request.ProjectType,
                budgetRange = request.BudgetRange,
                location = request.Location,
                products = request.Products
            }),
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.ContactRequests.Add(contactRequest);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new CreateContactRequestResponse
        {
            Id = (int)contactRequest.Id,
            Folio = $"SC-{now:yyyy}-{contactRequest.Id:0000}",
            Status = contactRequest.Status
        };

        return Ok(ApiResponse<CreateContactRequestResponse>.Ok(
            response,
            "Cotización registrada correctamente."));
    }
}
