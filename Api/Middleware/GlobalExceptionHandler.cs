using System.Diagnostics;
using Api.Extensions;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{

    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        if (exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation("Request cancelled by client. TraceId: {TraceId}", traceId);
            context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return true;
        }

        if (exception is DomainException domain)
        {
            var status = domain.Code switch
            {
                "Auth.InvalidCredentials" => StatusCodes.Status401Unauthorized,
                "Auth.RefreshTokenInvalid" => StatusCodes.Status401Unauthorized,
                "Auth.EmailAlreadyExists" => StatusCodes.Status409Conflict,
                "Auth.AccountDeactivated" => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest
            };

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(
                ApiProblemExtention.Create(status, domain.Message, domain.Code, null, traceId), ct);
            return true;
        }

        _logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);

        var problem = ApiProblemExtention.Create(
            StatusCodes.Status500InternalServerError,
            "An unexpected error occurred.",
            "Common.Unexpected",
            null,
            traceId);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }

}