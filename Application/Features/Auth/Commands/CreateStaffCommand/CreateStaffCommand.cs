using Domain.Common;
using MediatR;

namespace Application.Features.Auth.Commands.CreateStaffCommand;

public sealed record CreateStaffCommand(string Email, string FullName, string TemporaryPassword, string Role)
    : IRequest<Result<UserProfileDto>>;