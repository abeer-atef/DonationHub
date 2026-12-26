using Application.Features.Auth;
using Domain.Common;
using Domain.Common.Errors;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _users;
    public IdentityService(UserManager<ApplicationUser> users) => _users = users;

    public async Task<Result<UserProfileDto>> CreateUserAsync(string email, string fullName, string password,
        string language, string role, DateTime nowUtc, CancellationToken ct = default)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(), UserName = email, Email = email,
            FullName = fullName, PreferredLanguage = language, IsActive = true, CreatedAt = nowUtc
        };

        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
                return Result.Failure<UserProfileDto>(AuthErrors.EmailAlreadyExists);

            var errors = new Dictionary<string, string[]>
            {
                ["Password"] = result.Errors.Select(e => e.Description).ToArray()
            };
            return Result<UserProfileDto>.ValidationFailure(ValidationError.Failed, errors);
        }

        await _users.AddToRoleAsync(user, role);
        return Result.Success(await ToProfileAsync(user));
    }

    public async Task<Result<UserProfileDto>> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await _users.FindByEmailAsync(email);

        if (user is null || !await _users.CheckPasswordAsync(user, password))
            return Result.Failure<UserProfileDto>(AuthErrors.InvalidCredentials);  

        if (!user.IsActive)
            return Result.Failure<UserProfileDto>(AuthErrors.AccountDeactivated);

        return Result.Success(await ToProfileAsync(user));
    }

    public async Task<UserProfileDto?> FindByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _users.FindByIdAsync(id.ToString());
        return user is null ? null : await ToProfileAsync(user);
    }

    private async Task<UserProfileDto> ToProfileAsync(ApplicationUser u)
    {
        var roles = await _users.GetRolesAsync(u);
        return new UserProfileDto(u.Id, u.Email!, u.FullName, u.PreferredLanguage, u.IsActive, roles.ToList());
    }
}