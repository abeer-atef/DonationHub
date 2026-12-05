using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not DomainException ex)
            return false;

        var status = ex.Code switch
        {
            "Auth.InvalidCredentials" => StatusCodes.Status401Unauthorized,
            "Auth.RefreshTokenInvalid" => StatusCodes.Status401Unauthorized,
            "Auth.EmailAlreadyExists" => StatusCodes.Status409Conflict,
            "Auth.AccountDeactivated" => StatusCodes.Status403Forbidden,
            "Category.HasCampaigns" => StatusCodes.Status409Conflict,
            "Category.NotFound" => StatusCodes.Status404NotFound,
            "Category.DuplicateName" => StatusCodes.Status409Conflict,
            "Campaign.InvalidState" => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status400BadRequest
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { code = ex.Code, message = ex.Message }, ct);
        return true;
    }
}