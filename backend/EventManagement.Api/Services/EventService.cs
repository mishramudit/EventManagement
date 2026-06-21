using EventManagement.Api.DTOs;
using EventManagement.Api.Exceptions;
using EventManagement.Api.Models;
using EventManagement.Api.Storage;

namespace EventManagement.Api.Services;

public class EventService : IEventService
{
    private readonly InMemoryStore _store;
    private readonly TimeProvider _timeProvider;

    public EventService(InMemoryStore store, TimeProvider timeProvider)
    {
        _store = store;
        _timeProvider = timeProvider;
    }

    public Task<EventResponse> CreateEventAsync(CreateEventRequest request, CancellationToken cancellationToken = default)
    {
        var evt = new Event
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Date = request.Date,
            MaxCapacity = request.MaxCapacity
        };

        if (!_store.Events.TryAdd(evt.Id, evt))
        {
            throw new InvalidOperationException("Failed to create event.");
        }

        return Task.FromResult(MapToResponse(evt, registeredCount: 0));
    }

    public Task<IReadOnlyList<EventResponse>> GetAllEventsAsync(CancellationToken cancellationToken = default)
    {
        var events = _store.Events.Values
            .OrderBy(e => e.Date)
            .Select(e => MapToResponse(e, GetRegistrationCount(e.Id)))
            .ToList();

        return Task.FromResult<IReadOnlyList<EventResponse>>(events);
    }

    public Task<EventResponse> GetEventByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var evt = GetEventOrThrow(id);
        return Task.FromResult(MapToResponse(evt, GetRegistrationCount(id)));
    }

    public Task<EventResponse> UpdateEventAsync(Guid id, UpdateEventRequest request, CancellationToken cancellationToken = default)
    {
        var evt = GetEventOrThrow(id);
        var registeredCount = GetRegistrationCount(id);

        if (request.MaxCapacity < registeredCount)
        {
            throw new BusinessRuleException(
                $"Max capacity cannot be less than the current number of registrations ({registeredCount}).");
        }

        evt.Title = request.Title.Trim();
        evt.Description = request.Description.Trim();
        evt.Date = request.Date;
        evt.MaxCapacity = request.MaxCapacity;

        return Task.FromResult(MapToResponse(evt, registeredCount));
    }

    private Event GetEventOrThrow(Guid id)
    {
        if (!_store.Events.TryGetValue(id, out var evt))
        {
            throw new NotFoundException($"Event with id '{id}' was not found.");
        }

        return evt;
    }

    private int GetRegistrationCount(Guid eventId)
    {
        return _store.Registrations.Values.Count(r => r.EventId == eventId);
    }

    private EventResponse MapToResponse(Event evt, int registeredCount)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        return new EventResponse
        {
            Id = evt.Id,
            Title = evt.Title,
            Description = evt.Description,
            Date = evt.Date,
            MaxCapacity = evt.MaxCapacity,
            RegisteredCount = registeredCount,
            AvailableSpots = evt.MaxCapacity - registeredCount,
            IsPast = evt.Date < now
        };
    }
}
