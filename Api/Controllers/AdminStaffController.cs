using Api.Contracts;
using Api.Extensions;
using Application.Features.Auth.Commands.CreateStaffCommand;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/admin/staff")]
[Authorize(Roles = Roles.Admin)]
public class AdminStaffController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminStaffController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create(CreateStaffRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateStaffCommand(request.Email, request.FullName, request.TemporaryPassword, request.Role), ct);
        return result.IsFailure ? result.ToProblem() : StatusCode(StatusCodes.Status201Created, result.Value());
    }
}