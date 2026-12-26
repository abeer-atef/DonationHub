using Domain.Entities;
namespace Application.Features.Auth;

public interface ITokenIssuer
{
    Task<(AuthResponse Response, RefreshToken Token)> IssueAsync(
        UserProfileDto user, DateTime nowUtc, CancellationToken ct);
}