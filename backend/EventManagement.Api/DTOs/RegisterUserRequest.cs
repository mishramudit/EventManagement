using System.ComponentModel.DataAnnotations;

namespace EventManagement.Api.DTOs;

public class RegisterUserRequest
{
    [Required]
    [EmailAddress]
    [StringLength(320)]
    public string UserEmail { get; set; } = string.Empty;
}
