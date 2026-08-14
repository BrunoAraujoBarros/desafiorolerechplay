using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IncidentChallenge.Api.Data;
using IncidentChallenge.Api.Observability;

namespace IncidentChallenge.Api.Controllers;

[ApiController]
public sealed class SystemController(ChallengeDbContext db, ChallengeMetrics metrics) : ControllerBase
{
    /// <summary>Informa se a API está viva.</summary>
    [HttpGet("health/live")]
    public IActionResult Live() => Ok(new { status = "healthy" });

    /// <summary>Informa se a API consegue consultar o SQL Server.</summary>
    [HttpGet("health/ready")]
    public async Task<IActionResult> Ready(CancellationToken ct)
    {
        var ready = await db.Database.CanConnectAsync(ct);
        return ready
            ? Ok(new { status = "healthy", database = "connected" })
            : StatusCode(503, new { status = "unhealthy", database = "unavailable" });
    }

    /// <summary>Exibe volume, erros, média e P95 observados nesta instância.</summary>
    [HttpGet("api/diagnostics/metrics")]
    public IActionResult Metrics() => Ok(new
    {
        generatedAt = DateTimeOffset.UtcNow,
        endpoints = metrics.Snapshot()
    });
}

