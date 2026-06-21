using System.Collections.Concurrent;
using EventManagement.Api.Models;

namespace EventManagement.Api.Storage;

public class InMemoryStore
{
    public ConcurrentDictionary<Guid, Event> Events { get; } = new();
    public ConcurrentDictionary<Guid, Registration> Registrations { get; } = new();
}
