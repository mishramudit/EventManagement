namespace EventManagement.Api.DTOs;

public class AttendeeResponse
{
    public Guid RegistrationId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}
