using System.Diagnostics;
using IncidentChallenge.Api.Observability;

namespace IncidentChallenge.Api.Middleware;

public sealed class RequestMetricsMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ChallengeMetrics metrics)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            metrics.Record(
                context.Request.Path.Value ?? "unknown",
                stopwatch.Elapsed.TotalMilliseconds,
                context.Response.StatusCode);
        }
    }
}

