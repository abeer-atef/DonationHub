using Domain.Common;
using Domain.Common.Errors;
using MediatR;

namespace Application.Features.Auth.Queries.GetMeQuery;

public sealed class GetMeQueryHandler : IRequestHandler<GetMeQuery, Result<UserProfileDto>>
{
    private readonly IIdentityService _identity;
    public GetMeQueryHandler(IIdentityService identity) => _identity = identity;

    public async Task<Result<UserProfileDto>> Handle(GetMeQuery r, CancellationToken ct)
    {
        var user = await _identity.FindByIdAsync(r.UserId, ct);
        return user is null
            ? Result.Failure<UserProfileDto>(AuthErrors.Unauthorized)
            : Result.Success(user);
    }
}