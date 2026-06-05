using Microsoft.AspNetCore.Mvc;
using SeguridadCatalogo.Api.Dtos.Contact;
using SeguridadCatalogo.Api.Services.Contact;
using SeguridadCatalogo.Api.Support.Responses;

namespace SeguridadCatalogo.Api.Controllers;

[ApiController]
[Route("api/contact-requests")]
public sealed class ContactRequestsController : ControllerBase
{
    private readonly IContactRequestService _contactRequestService;

    public ContactRequestsController(IContactRequestService contactRequestService)
    {
        _contactRequestService = contactRequestService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CreateContactRequestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CreateContactRequestResponse>>> Create(
        [FromBody] CreateContactRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await _contactRequestService.CreateAsync(
            request,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString(),
            cancellationToken);

        return Ok(ApiResponse<CreateContactRequestResponse>.Ok(
            response,
            "Solicitud registrada correctamente."));
    }
}
