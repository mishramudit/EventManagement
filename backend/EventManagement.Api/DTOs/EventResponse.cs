namespace EventManagement.Api.DTOs;

public class EventResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int MaxCapacity { get; set; }
    public int RegisteredCount { get; set; }
    public int AvailableSpots { get; set; }
    public bool IsPast { get; set; }
}
