using EventManagement.Api.DTOs;
using EventManagement.Api.Exceptions;
using EventManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/events/{eventId:guid}/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    public async Task<ActionResult<AttendeeResponse>> RegisterUser(
        Guid eventId,
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var attendee = await _registrationService.RegisterUserAsync(eventId, request, cancellationToken);
            return CreatedAtAction(nameof(GetAttendees), new { eventId }, attendee);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ErrorResponse { Message = ex.Message });
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpDelete("{userEmail}")]
    public async Task<IActionResult> UnregisterUser(
        Guid eventId,
        string userEmail,
        CancellationToken cancellationToken)
    {
        try
        {
            await _registrationService.UnregisterUserAsync(eventId, userEmail, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AttendeeResponse>>> GetAttendees(
        Guid eventId,
        CancellationToken cancellationToken)
    {
        try
        {
            var attendees = await _registrationService.GetAttendeesAsync(eventId, cancellationToken);
            return Ok(attendees);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ErrorResponse { Message = ex.Message });
        }
    }
}
