using EventManagement.Api.DTOs;
using EventManagement.Api.Exceptions;
using EventManagement.Api.Models;
using EventManagement.Api.Services;
using EventManagement.Api.Storage;

namespace EventManagement.Tests;

public class EventServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly FakeTimeProvider _timeProvider = new(new DateTime(2026, 6, 21, 12, 0, 0, DateTimeKind.Utc));
    private readonly EventService _sut;

    public EventServiceTests()
    {
        _sut = new EventService(_store, _timeProvider);
    }

    [Fact]
    public async Task CreateEventAsync_CreatesEventWithCorrectValues()
    {
        var request = new CreateEventRequest
        {
            Title = "  Team Meetup  ",
            Description = "Quarterly sync",
            Date = new DateTime(2026, 7, 1, 18, 0, 0, DateTimeKind.Utc),
            MaxCapacity = 50
        };

        var result = await _sut.CreateEventAsync(request);

        Assert.Equal("Team Meetup", result.Title);
        Assert.Equal("Quarterly sync", result.Description);
        Assert.Equal(50, result.MaxCapacity);
        Assert.Equal(0, result.RegisteredCount);
        Assert.Equal(50, result.AvailableSpots);
        Assert.False(result.IsPast);
        Assert.Single(_store.Events);
    }

    [Fact]
    public async Task GetEventByIdAsync_ReturnsEvent_WhenExists()
    {
        var created = await _sut.CreateEventAsync(CreateSampleRequest());

        var result = await _sut.GetEventByIdAsync(created.Id);

        Assert.Equal(created.Id, result.Id);
        Assert.Equal(created.Title, result.Title);
    }

    [Fact]
    public async Task GetEventByIdAsync_ThrowsNotFound_WhenMissing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetEventByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllEventsAsync_ReturnsEventsOrderedByDate()
    {
        await _sut.CreateEventAsync(new CreateEventRequest
        {
            Title = "Later",
            Description = "Desc",
            Date = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc),
            MaxCapacity = 10
        });
        await _sut.CreateEventAsync(new CreateEventRequest
        {
            Title = "Sooner",
            Description = "Desc",
            Date = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            MaxCapacity = 10
        });

        var results = await _sut.GetAllEventsAsync();

        Assert.Equal(2, results.Count);
        Assert.Equal("Sooner", results[0].Title);
        Assert.Equal("Later", results[1].Title);
    }

    [Fact]
    public async Task UpdateEventAsync_UpdatesEvent_WhenValid()
    {
        var created = await _sut.CreateEventAsync(CreateSampleRequest());

        var updated = await _sut.UpdateEventAsync(created.Id, new UpdateEventRequest
        {
            Title = "Updated Title",
            Description = "Updated Description",
            Date = new DateTime(2026, 7, 15, 10, 0, 0, DateTimeKind.Utc),
            MaxCapacity = 100
        });

        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal("Updated Description", updated.Description);
        Assert.Equal(100, updated.MaxCapacity);
    }

    [Fact]
    public async Task UpdateEventAsync_ThrowsNotFound_WhenMissing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.UpdateEventAsync(Guid.NewGuid(), new UpdateEventRequest
            {
                Title = "Title",
                Description = "Desc",
                Date = DateTime.UtcNow.AddDays(1),
                MaxCapacity = 10
            }));
    }

    [Fact]
    public async Task UpdateEventAsync_ThrowsBusinessRule_WhenCapacityBelowRegistrations()
    {
        var created = await _sut.CreateEventAsync(CreateSampleRequest(maxCapacity: 2));
        SeedRegistration(created.Id, "user1@test.com");
        SeedRegistration(created.Id, "user2@test.com");

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.UpdateEventAsync(created.Id, new UpdateEventRequest
            {
                Title = created.Title,
                Description = created.Description,
                Date = created.Date,
                MaxCapacity = 1
            }));

        Assert.Contains("Max capacity cannot be less than", exception.Message);
    }

    [Fact]
    public async Task GetEventByIdAsync_MarksPastEvents()
    {
        var created = await _sut.CreateEventAsync(new CreateEventRequest
        {
            Title = "Past Event",
            Description = "Desc",
            Date = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            MaxCapacity = 10
        });

        var result = await _sut.GetEventByIdAsync(created.Id);

        Assert.True(result.IsPast);
    }

    private static CreateEventRequest CreateSampleRequest(int maxCapacity = 50) => new()
    {
        Title = "Sample Event",
        Description = "Sample Description",
        Date = new DateTime(2026, 7, 1, 18, 0, 0, DateTimeKind.Utc),
        MaxCapacity = maxCapacity
    };

    private void SeedRegistration(Guid eventId, string email)
    {
        var registrationId = Guid.NewGuid();
        _store.Registrations[registrationId] = new Registration
        {
            Id = registrationId,
            EventId = eventId,
            UserEmail = email.ToLowerInvariant(),
            RegisteredAt = _timeProvider.GetUtcNow().UtcDateTime
        };
    }
}
