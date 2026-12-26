using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.RefreshCommand;
public sealed record RefreshCommand(string RefreshToken) : IRequest<Result<AuthResponse>>;
