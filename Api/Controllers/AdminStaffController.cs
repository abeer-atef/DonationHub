using Application.Features.Auth;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/admin/staff")]
[Authorize(Roles = Roles.Admin)]
public class AdminStaffController : ControllerBase
{
    private readonly IAuthService _auth;

    public AdminStaffController(IAuthService auth) => _auth = auth;

    [HttpPost]
    public async Task<IActionResult> Create(CreateStaffRequest request, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await _auth.CreateStaffAsync(request, ct));
}