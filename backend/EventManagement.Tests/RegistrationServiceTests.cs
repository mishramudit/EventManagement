using EventManagement.Api.DTOs;
using EventManagement.Api.Exceptions;
using EventManagement.Api.Models;
using EventManagement.Api.Services;
using EventManagement.Api.Storage;

namespace EventManagement.Tests;

public class RegistrationServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly FakeTimeProvider _timeProvider = new(new DateTime(2026, 6, 21, 12, 0, 0, DateTimeKind.Utc));
    private readonly RegistrationService _sut;
    private readonly Guid _eventId = Guid.NewGuid();

    public RegistrationServiceTests()
    {
        _sut = new RegistrationService(_store, _timeProvider);
        SeedEvent(_eventId, new DateTime(2026, 7, 1, 18, 0, 0, DateTimeKind.Utc), maxCapacity: 2);
    }

    [Fact]
    public async Task RegisterUserAsync_RegistersUser_WhenValid()
    {
        var result = await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest
        {
            UserEmail = "  Attendee@Example.com "
        });

        Assert.Equal("attendee@example.com", result.UserEmail);
        Assert.Single(_store.Registrations);
    }

    [Fact]
    public async Task RegisterUserAsync_ThrowsNotFound_WhenEventMissing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.RegisterUserAsync(Guid.NewGuid(), new RegisterUserRequest { UserEmail = "user@test.com" }));
    }

    [Fact]
    public async Task RegisterUserAsync_ThrowsBusinessRule_WhenEventIsPast()
    {
        var pastEventId = Guid.NewGuid();
        SeedEvent(pastEventId, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), maxCapacity: 10);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RegisterUserAsync(pastEventId, new RegisterUserRequest { UserEmail = "user@test.com" }));

        Assert.Equal("Cannot register for past events.", exception.Message);
    }

    [Fact]
    public async Task RegisterUserAsync_ThrowsBusinessRule_WhenAtCapacity()
    {
        await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "user1@test.com" });
        await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "user2@test.com" });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "user3@test.com" }));

        Assert.Equal("Event has reached maximum capacity.", exception.Message);
    }

    [Fact]
    public async Task RegisterUserAsync_ThrowsBusinessRule_WhenDuplicateRegistration()
    {
        await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "user@test.com" });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "USER@TEST.COM" }));

        Assert.Equal("User is already registered for this event.", exception.Message);
    }

    [Fact]
    public async Task UnregisterUserAsync_RemovesRegistration_WhenExists()
    {
        await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "user@test.com" });

        await _sut.UnregisterUserAsync(_eventId, "USER@TEST.COM");

        Assert.Empty(_store.Registrations);
    }

    [Fact]
    public async Task UnregisterUserAsync_ThrowsNotFound_WhenRegistrationMissing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.UnregisterUserAsync(_eventId, "missing@test.com"));
    }

    [Fact]
    public async Task GetAttendeesAsync_ReturnsRegisteredUsers()
    {
        await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "first@test.com" });
        await _sut.RegisterUserAsync(_eventId, new RegisterUserRequest { UserEmail = "second@test.com" });

        var attendees = await _sut.GetAttendeesAsync(_eventId);

        Assert.Equal(2, attendees.Count);
        Assert.Contains(attendees, a => a.UserEmail == "first@test.com");
        Assert.Contains(attendees, a => a.UserEmail == "second@test.com");
    }

    [Fact]
    public async Task GetAttendeesAsync_ThrowsNotFound_WhenEventMissing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetAttendeesAsync(Guid.NewGuid()));
    }

    private void SeedEvent(Guid id, DateTime date, int maxCapacity)
    {
        _store.Events[id] = new Event
        {
            Id = id,
            Title = "Test Event",
            Description = "Test Description",
            Date = date,
            MaxCapacity = maxCapacity
        };
    }
}
