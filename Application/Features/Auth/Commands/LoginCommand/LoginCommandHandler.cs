
using Application.Interfaces;
using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.LoginCommand;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identity;
    private readonly ITokenIssuer _issuer;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public LoginCommandHandler(IIdentityService identity, ITokenIssuer issuer, IUnitOfWork uow, TimeProvider time)
    { _identity = identity; _issuer = issuer; _uow = uow; _time = time; }

    public async Task<Result<AuthResponse>> Handle(LoginCommand r, CancellationToken ct)
    {
        var user = await _identity.ValidateCredentialsAsync(r.Email, r.Password, ct);
        if (user.IsFailure)
            return Result.Failure<AuthResponse>(user.Error!);

        var (response, _) = await _issuer.IssueAsync(user.Value(), _time.GetUtcNow().UtcDateTime, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Success(response);
    }
}