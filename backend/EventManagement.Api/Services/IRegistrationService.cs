using EventManagement.Api.DTOs;

namespace EventManagement.Api.Services;

public interface IRegistrationService
{
    Task<AttendeeResponse> RegisterUserAsync(Guid eventId, RegisterUserRequest request, CancellationToken cancellationToken = default);
    Task UnregisterUserAsync(Guid eventId, string userEmail, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AttendeeResponse>> GetAttendeesAsync(Guid eventId, CancellationToken cancellationToken = default);
}
