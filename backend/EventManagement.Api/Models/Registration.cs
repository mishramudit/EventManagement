namespace EventManagement.Api.Models;

public class Registration
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}
