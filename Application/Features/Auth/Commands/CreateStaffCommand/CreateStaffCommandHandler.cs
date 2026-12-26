using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.CreateStaffCommand;

public sealed class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, Result<UserProfileDto>>
{
    private readonly IIdentityService _identity;
    private readonly TimeProvider _time;
    public CreateStaffCommandHandler(IIdentityService identity, TimeProvider time) { _identity = identity; _time = time; }

    public Task<Result<UserProfileDto>> Handle(CreateStaffCommand r, CancellationToken ct)
        => _identity.CreateUserAsync(r.Email, r.FullName, r.TemporaryPassword, "en",
            r.Role, _time.GetUtcNow().UtcDateTime, ct);
}