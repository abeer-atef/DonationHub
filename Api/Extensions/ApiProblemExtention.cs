using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Extensions;

public static class ApiProblemExtention
{
    public static ProblemDetails Create(
        int status, string title, string code,
        IReadOnlyDictionary<string, string[]>? errors,
        string? traceId = null)
    {
        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{status}",
            Title = title,
            Status = status,
            Extensions =
            {
                ["code"] = code,
                ["traceId"] = Activity.Current?.Id ?? traceId ?? "unknown",
                ["errors"] = errors ?? new Dictionary<string, string[]>()
            }
        };

        return problem;
    }
}