using System.ComponentModel.DataAnnotations;
namespace Application.Features.Auth;

public class RefreshRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}