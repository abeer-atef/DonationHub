using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Queries.GetMeQuery;
public sealed record GetMeQuery(Guid UserId) : IRequest<Result<UserProfileDto>>;
