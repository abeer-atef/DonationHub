using System.ComponentModel.DataAnnotations;

namespace Application.Features.Auth;

public class RegisterRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [RegularExpression("^(en|ar)$", ErrorMessage = "PreferredLanguage must be 'en' or 'ar'.")]
    public string PreferredLanguage { get; set; } = "en";
}