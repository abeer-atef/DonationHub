namespace Api.Contracts;

public sealed record RegisterRequest(
    string Email,
    string FullName,
    string Password,
    string PreferredLanguage = "en");

public sealed record LoginRequest(
    string Email,
    string Password);

public sealed record RefreshRequest(
    string RefreshToken);

public sealed record CreateStaffRequest(
    string Email,
    string FullName,
    string TemporaryPassword,
    string Role);