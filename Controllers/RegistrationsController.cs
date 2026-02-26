using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;
using EventManagement.Api.Services;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/events")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost("{id:guid}/registrations")]
    public ActionResult<Registration> CreateRegistration(Guid id, [FromBody] RegistrationRequest request)
    {
        if (request.UserId == Guid.Empty)
        {
            return BadRequest("UserId is required.");
        }

        var registration = _registrationService.CreateRegistration(id, request.UserId);

        if (registration is null)
        {
            return BadRequest("Unable to register. Event may not exist, user may not exist, user may already be registered, or event may be at capacity.");
        }

        return Created($"/api/events/{id}/registrations/{registration.Id}", new { registration.Id });
    }

    [HttpGet("{eventId:guid}/registrations/{registrationId:guid}")]
    public ActionResult<Registration> GetRegistration(Guid eventId, Guid registrationId)
    {
        return Ok();
    }
}

public class RegistrationRequest
{
    public Guid UserId { get; set; }
}