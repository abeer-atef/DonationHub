// CreateStaffRequest.cs
using System.ComponentModel.DataAnnotations;
namespace Application.Features.Auth;

public class CreateStaffRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string TemporaryPassword { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;   // Admin or CampaignManager
}