using Application.Features.Auth;
using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.LoginCommand;

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponse>>;
