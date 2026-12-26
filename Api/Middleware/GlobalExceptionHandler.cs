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