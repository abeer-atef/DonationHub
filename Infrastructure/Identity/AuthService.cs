using Application.Interfaces;
using Application.Features.Auth;
using Application.Options;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IGenericRepository<RefreshToken> _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokens;
    private readonly JwtOptions _jwt;
    private readonly TimeProvider _time;

    public AuthService(
        UserManager<ApplicationUser> users,
        IGenericRepository<RefreshToken> refreshTokens,
        IUnitOfWork uow,
        ITokenService tokens,
        IOptions<JwtOptions> jwt,
        TimeProvider time)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _uow = uow;
        _tokens = tokens;
        _jwt = jwt.Value;
        _time = time;
    }

    private DateTime Now() => _time.GetUtcNow().UtcDateTime;

    private async Task<ApplicationUser> CreateUserAsync(
    string email, string fullName, string password, string language, string role)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = fullName,
            PreferredLanguage = language,
            IsActive = true,
            CreatedAt = Now()
        };

        var result = await _users.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
                throw new DomainException("Auth.EmailAlreadyExists", "Email is already registered.");

            throw new DomainException(
                "Auth.ValidationFailed",
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        await _users.AddToRoleAsync(user, role);
        return user;
    }

    public async Task<UserProfileDto> RegisterAsync(
        RegisterRequest request)
    {
        var user = await CreateUserAsync(
            request.Email,
            request.FullName,
            request.Password,
            request.PreferredLanguage,
            Roles.Donor);

        return await ToProfileAsync(user);
    }

    private async Task<UserProfileDto> ToProfileAsync(ApplicationUser user)
    {
        var roles = await _users.GetRolesAsync(user);

        return new UserProfileDto(
            user.Id,
            user.Email!,
            user.FullName,
            user.PreferredLanguage,
            user.IsActive,
            roles.ToList());
    }

    private async Task<(AuthResponse Response, RefreshToken Token)> IssueTokensAsync(
    ApplicationUser user, DateTime now)
    {
        var roles = await _users.GetRolesAsync(user);

        var access = _tokens.CreateAccessToken(user.Id, user.Email!, roles, now);

        var rawRefresh = _tokens.GenerateRefreshToken();
        var refreshEntity = RefreshToken.Create(
            user.Id,
            _tokens.Hash(rawRefresh),
            now,
            now.AddDays(_jwt.RefreshTokenExpiryDays)
            );

        await _refreshTokens.AddAsync(refreshEntity);

        var response = new AuthResponse(access.AccessToken, rawRefresh, access.ExpiresAtUtc);
        return (response, refreshEntity);
    }


    public async Task<AuthResponse> LoginAsync(
    LoginRequest request)
    {
        var user = await _users.FindByEmailAsync(request.Email);

        if (user is null || !await _users.CheckPasswordAsync(user, request.Password))
            throw new DomainException("Auth.InvalidCredentials", "Invalid email or password.");

        if (!user.IsActive)
            throw new DomainException("Auth.AccountDeactivated", "Account is deactivated.");

        var (response, _) = await IssueTokensAsync(user, Now());
        await _uow.SaveChangesAsync();

        return response;
    }

    public Task<AuthResponse> RefreshAsync(string refreshToken)
    => throw new NotImplementedException();

    public Task LogoutAsync(Guid userId, string refreshToken)
        => throw new NotImplementedException();

    public Task<UserProfileDto> GetProfileAsync(Guid userId)
        => throw new NotImplementedException();

    public Task<UserProfileDto> CreateStaffAsync(CreateStaffRequest request)
        => throw new NotImplementedException();
}