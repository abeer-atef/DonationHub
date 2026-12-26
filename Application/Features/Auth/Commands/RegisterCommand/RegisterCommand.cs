using Application.Features.Auth;
using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.RegisterCommand;
public sealed record RegisterCommand(string Email, string FullName, string Password, string PreferredLanguage)
    : IRequest<Result<UserProfileDto>>;