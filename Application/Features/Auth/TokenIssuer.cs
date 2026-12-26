using Application.Interfaces;
using Application.Options;
using Domain.Entities;
using Microsoft.Extensions.Options;

namespace Application.Features.Auth;

public sealed class TokenIssuer : ITokenIssuer
{
    private readonly ITokenService _tokens;
    private readonly IGenericRepository<RefreshToken> _repo;
    private readonly JwtOptions _jwt;

    public TokenIssuer(ITokenService tokens, IGenericRepository<RefreshToken> repo, IOptions<JwtOptions> jwt)
    {
        _tokens = tokens; _repo = repo; _jwt = jwt.Value;
    }

    public async Task<(AuthResponse Response, RefreshToken Token)> IssueAsync(
        UserProfileDto user, DateTime nowUtc, CancellationToken ct)
    {
        var access = _tokens.CreateAccessToken(user.Id, user.Email, user.Roles, nowUtc);

        var raw = _tokens.GenerateRefreshToken();
        var entity = RefreshToken.Create(user.Id, _tokens.Hash(raw), nowUtc,
            nowUtc.AddDays(_jwt.RefreshTokenExpiryDays));   

        await _repo.AddAsync(entity, ct);                  
        return (new AuthResponse(access.AccessToken, raw, access.ExpiresAtUtc), entity);
    }
}