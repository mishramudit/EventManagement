using EventManagement.Api.DTOs;
using EventManagement.Api.Exceptions;
using EventManagement.Api.Models;
using EventManagement.Api.Storage;

namespace EventManagement.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly InMemoryStore _store;
    private readonly TimeProvider _timeProvider;

    public RegistrationService(InMemoryStore store, TimeProvider timeProvider)
    {
        _store = store;
        _timeProvider = timeProvider;
    }

    public Task<AttendeeResponse> RegisterUserAsync(
        Guid eventId,
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var evt = GetEventOrThrow(eventId);
        var normalizedEmail = NormalizeEmail(request.UserEmail);
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        if (evt.Date < now)
        {
            throw new BusinessRuleException("Cannot register for past events.");
        }

        var existingRegistration = _store.Registrations.Values
            .FirstOrDefault(r => r.EventId == eventId &&
                                 string.Equals(r.UserEmail, normalizedEmail, StringComparison.OrdinalIgnoreCase));

        if (existingRegistration is not null)
        {
            throw new BusinessRuleException("User is already registered for this event.");
        }

        var registeredCount = _store.Registrations.Values.Count(r => r.EventId == eventId);
        if (registeredCount >= evt.MaxCapacity)
        {
            throw new BusinessRuleException("Event has reached maximum capacity.");
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserEmail = normalizedEmail,
            RegisteredAt = now
        };

        if (!_store.Registrations.TryAdd(registration.Id, registration))
        {
            throw new InvalidOperationException("Failed to register user.");
        }

        return Task.FromResult(new AttendeeResponse
        {
            RegistrationId = registration.Id,
            UserEmail = registration.UserEmail,
            RegisteredAt = registration.RegisteredAt
        });
    }

    public Task UnregisterUserAsync(Guid eventId, string userEmail, CancellationToken cancellationToken = default)
    {
        GetEventOrThrow(eventId);
        var normalizedEmail = NormalizeEmail(userEmail);

        var registration = _store.Registrations.Values
            .FirstOrDefault(r => r.EventId == eventId &&
                                 string.Equals(r.UserEmail, normalizedEmail, StringComparison.OrdinalIgnoreCase));

        if (registration is null)
        {
            throw new NotFoundException("Registration not found for the specified user and event.");
        }

        if (!_store.Registrations.TryRemove(registration.Id, out _))
        {
            throw new InvalidOperationException("Failed to unregister user.");
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<AttendeeResponse>> GetAttendeesAsync(
        Guid eventId,
        CancellationToken cancellationToken = default)
    {
        GetEventOrThrow(eventId);

        var attendees = _store.Registrations.Values
            .Where(r => r.EventId == eventId)
            .OrderBy(r => r.RegisteredAt)
            .Select(r => new AttendeeResponse
            {
                RegistrationId = r.Id,
                UserEmail = r.UserEmail,
                RegisteredAt = r.RegisteredAt
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<AttendeeResponse>>(attendees);
    }

    private Event GetEventOrThrow(Guid id)
    {
        if (!_store.Events.TryGetValue(id, out var evt))
        {
            throw new NotFoundException($"Event with id '{id}' was not found.");
        }

        return evt;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
