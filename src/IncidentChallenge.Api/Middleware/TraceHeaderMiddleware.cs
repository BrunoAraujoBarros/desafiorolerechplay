using System.Diagnostics;

namespace IncidentChallenge.Api.Middleware;

public sealed class TraceHeaderMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Trace-Id"] =
            Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        await next(context);
    }
}

