using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.LogoutCommand;
public sealed record LogoutCommand(Guid UserId, string RefreshToken) : IRequest<Result>;
