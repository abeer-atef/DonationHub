using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Commands.RefreshCommand;
public sealed class RefreshCommandHandler : IRequestHandler<RefreshCommand, Result<AuthResponse>>
{
    private readonly IAppDbContext _db;
    private readonly IIdentityService _identity;
    private readonly ITokenService _tokens;
    private readonly ITokenIssuer _issuer;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public RefreshCommandHandler(IAppDbContext db, IIdentityService identity, ITokenService tokens,
        ITokenIssuer issuer, IUnitOfWork uow, TimeProvider time)
    { _db = db; _identity = identity; _tokens = tokens; _issuer = issuer; _uow = uow; _time = time; }

    public async Task<Result<AuthResponse>> Handle(RefreshCommand r, CancellationToken ct)
    {
        var now = _time.GetUtcNow().UtcDateTime;
        var hash = _tokens.Hash(r.RefreshToken);

        var old = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (old is null || !old.IsActive(now))
            return Result.Failure<AuthResponse>(AuthErrors.RefreshTokenInvalid);

        var user = await _identity.FindByIdAsync(old.UserId, ct);
        if (user is null)
            return Result.Failure<AuthResponse>(AuthErrors.RefreshTokenInvalid);
        if (!user.IsActive)
            return Result.Failure<AuthResponse>(AuthErrors.AccountDeactivated);

        var (response, newToken) = await _issuer.IssueAsync(user, now, ct);
        old.ReplaceWith(newToken.Id, now);

        await _uow.SaveChangesAsync(ct);   
        return Result.Success(response);
    }
}