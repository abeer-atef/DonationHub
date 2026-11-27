namespace Application.Features.Auth;

public record UserProfileDto(
    Guid Id,
    string Email,
    string FullName,
    string PreferredLanguage,
    bool IsActive,
    IReadOnlyList<string> Roles);