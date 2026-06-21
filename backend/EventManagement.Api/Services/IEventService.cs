using EventManagement.Api.DTOs;

namespace EventManagement.Api.Services;

public interface IEventService
{
    Task<EventResponse> CreateEventAsync(CreateEventRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventResponse>> GetAllEventsAsync(CancellationToken cancellationToken = default);
    Task<EventResponse> GetEventByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EventResponse> UpdateEventAsync(Guid id, UpdateEventRequest request, CancellationToken cancellationToken = default);
}
