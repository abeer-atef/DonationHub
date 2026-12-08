using Application.Interfaces;
using Application.Features.Auth;
using Application.Options;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly AppDbContext _db;
    private readonly IGenericRepository<RefreshToken> _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokens;
    private readonly JwtOptions _jwt;
    private readonly TimeProvider _time;

    public AuthService(
        UserManager<ApplicationUser> users,
        AppDbContext db,
        IGenericRepository<RefreshToken> refreshTokens,
        IUnitOfWork uow,
        ITokenService tokens,
        IOptions<JwtOptions> jwt,
        TimeProvider time)
    {
        _users = users;
        _db = db;
        _refreshTokens = refreshTokens;
        _uow = uow;
        _tokens = tokens;
        _jwt = jwt.Value;
        _time = time;
    }

    private DateTime Now() => _time.GetUtcNow().UtcDateTime;

    private async Task<ApplicationUser> CreateUserAsync(
    string email, string fullName, string password, string language, string role, CancellationToken ct)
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
            throw new DomainException(
                "Auth.ValidationFailed",
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        await _users.AddToRoleAsync(user, role);
        return user;
    }

    public async Task<UserProfileDto> RegisterAsync(
        RegisterRequest request, CancellationToken ct)
    {
        var user = await CreateUserAsync(
            request.Email,
            request.FullName,
            request.Password,
            request.PreferredLanguage,
            Roles.Donor,
            ct);

        return await ToProfileAsync(user, ct);
    }

    private async Task<UserProfileDto> ToProfileAsync(ApplicationUser user, CancellationToken ct)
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
    ApplicationUser user, DateTime now, CancellationToken ct)
    {
        var roles = await _users.GetRolesAsync(user);

        var access = _tokens.CreateAccessToken(user.Id, user.Email!, roles, now);

        var rawRefresh = _tokens.GenerateRefreshToken();
        var refreshEntity = RefreshToken.Create(
            user.Id,
            _tokens.Hash(rawRefresh),
            now.AddDays(_jwt.RefreshTokenExpiryDays),
            now
            );

        await _refreshTokens.AddAsync(refreshEntity);

        var response = new AuthResponse(access.AccessToken, rawRefresh, access.ExpiresAtUtc);
        return (response, refreshEntity);
    }


    public async Task<AuthResponse> LoginAsync(
    LoginRequest request, CancellationToken ct)
    {
        var user = await _users.FindByEmailAsync(request.Email);

        if (user is null || !await _users.CheckPasswordAsync(user, request.Password))
            throw new DomainException("Auth.InvalidCredentials", "Invalid email or password.");

        if (!user.IsActive)
            throw new DomainException("Auth.AccountDeactivated", "Account is deactivated.");

        var (response, _) = await IssueTokensAsync(user, Now(), ct);
        await _uow.SaveChangesAsync();

        return response;
    }

    public async Task<AuthResponse> RefreshAsync(
    string refreshToken, CancellationToken ct)
    {
        var now = Now();
        var hash = _tokens.Hash(refreshToken);

        var old = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (old is null || !old.IsActive(now))
            throw new DomainException("Auth.RefreshTokenInvalid", "Refresh token is invalid.");

        var user = await _users.FindByIdAsync(old.UserId.ToString());
        if (user is null)
            throw new DomainException("Auth.RefreshTokenInvalid", "Refresh token is invalid.");

        if (!user.IsActive)
            throw new DomainException("Auth.AccountDeactivated", "Account is deactivated.");

        var (response, newToken) = await IssueTokensAsync(user, now, ct);

        old.ReplaceWith(newToken.Id, now);

        await _uow.SaveChangesAsync();
        return response;
    }

    public async Task LogoutAsync(
    Guid userId, string refreshToken, CancellationToken ct)
    {
        var now = Now();
        var hash = _tokens.Hash(refreshToken);

        var token = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.UserId == userId);

        if (token is null || !token.IsActive(now))
            return;

        token.Revoke(now);
        await _uow.SaveChangesAsync();
    }

    public async Task<UserProfileDto> GetProfileAsync(
    Guid userId, CancellationToken ct)
    {
        var user = await _users.FindByIdAsync(userId.ToString())
            ?? throw new DomainException("Auth.InvalidCredentials", "User not found.");

        return await ToProfileAsync(user, ct);
    }

    public async Task<UserProfileDto> CreateStaffAsync(
    CreateStaffRequest request, CancellationToken ct)
    {
        if (request.Role is not (Roles.Admin or Roles.CampaignManager))
            throw new DomainException("Admin.InvalidRole", "Role must be Admin or CampaignManager.");

        var user = await CreateUserAsync(
            request.Email,
            request.FullName,
            request.TemporaryPassword,
            "en",
            request.Role,
            ct);

        return await ToProfileAsync(user, ct);
    }
}