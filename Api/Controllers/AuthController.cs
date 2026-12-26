using Api.Contracts;
using Api.Extensions;
using Application.Features.Auth.Commands.LoginCommand;
using Application.Features.Auth.Commands.LogoutCommand;
using Application.Features.Auth.Commands.RefreshCommand;
using Application.Features.Auth.Commands.RegisterCommand;
using Application.Features.Auth.Queries.GetMeQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator) => _mediator = mediator;

    private Guid CurrentUserId => User.GetUserId();

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
        new RegisterCommand(request.Email, request.FullName, request.Password, request.PreferredLanguage), ct);
        return result.IsFailure ? result.ToProblem() : StatusCode(StatusCodes.Status201Created, result.Value());
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
        => (await _mediator.Send(new LoginCommand(request.Email, request.Password), ct)).ToActionResult();

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken ct)
        => (await _mediator.Send(new RefreshCommand(request.RefreshToken), ct)).ToActionResult();

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken ct)
        => (await _mediator.Send(new LogoutCommand(CurrentUserId, request.RefreshToken), ct)).ToActionResult();


    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken ct)
        =>(await _mediator.Send(new GetMeQuery(CurrentUserId),ct)).ToActionResult();
}