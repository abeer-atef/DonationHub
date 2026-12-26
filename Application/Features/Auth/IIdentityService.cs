using Domain.Common;
namespace Application.Features.Auth;

public interface IIdentityService
{
    Task<Result<UserProfileDto>> CreateUserAsync(string email, string fullName, string password,
        string language, string role, DateTime nowUtc, CancellationToken ct = default);

    Task<Result<UserProfileDto>> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default);

    Task<UserProfileDto?> FindByIdAsync(Guid id, CancellationToken ct = default);
}