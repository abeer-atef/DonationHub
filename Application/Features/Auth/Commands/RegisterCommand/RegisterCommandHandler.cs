// RegisterCommandHandler.cs
using Application.Features.Auth;
using Domain.Common;
using Domain.Constants;
using MediatR;

namespace Application.Features.Auth.Commands.RegisterCommand;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<UserProfileDto>>
{
    private readonly IIdentityService _identity;
    private readonly TimeProvider _time;
    public RegisterCommandHandler(IIdentityService identity, TimeProvider time) { _identity = identity; _time = time; }

    public Task<Result<UserProfileDto>> Handle(RegisterCommand r, CancellationToken ct)
        => _identity.CreateUserAsync(r.Email, r.FullName, r.Password, r.PreferredLanguage,
            Roles.Donor, _time.GetUtcNow().UtcDateTime, ct);
}