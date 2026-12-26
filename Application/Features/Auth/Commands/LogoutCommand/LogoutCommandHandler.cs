using Application.Interfaces;
using Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Commands.LogoutCommand;
public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IAppDbContext _db;
    private readonly ITokenService _tokens;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public LogoutCommandHandler(IAppDbContext db, ITokenService tokens, IUnitOfWork uow, TimeProvider time)
    { _db = db; _tokens = tokens; _uow = uow; _time = time; }

    public async Task<Result> Handle(LogoutCommand r, CancellationToken ct)
    {
        var now = _time.GetUtcNow().UtcDateTime;
        var hash = _tokens.Hash(r.RefreshToken);

        var token = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.UserId == r.UserId, ct);

        if (token is null || !token.IsActive(now))
            return Result.Success();            

        token.Revoke(now);
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }
}