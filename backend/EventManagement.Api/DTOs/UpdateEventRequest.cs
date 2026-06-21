using System.ComponentModel.DataAnnotations;

namespace EventManagement.Api.DTOs;

public class UpdateEventRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Max capacity must be at least 1.")]
    public int MaxCapacity { get; set; }
}
