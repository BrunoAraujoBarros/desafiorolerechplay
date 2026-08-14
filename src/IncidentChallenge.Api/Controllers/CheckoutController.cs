using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using IncidentChallenge.Api.Services;

namespace IncidentChallenge.Api.Controllers;

[ApiController]
[Route("api/incidents/checkout")]
public sealed class CheckoutController(CheckoutService checkout) : ControllerBase
{
    /// <summary>Simula o checkout que apresentou lentidão e erros intermitentes.</summary>
    /// <param name="mode">success, slow ou error.</param>
    /// <param name="ct">Token de cancelamento.</param>
    [HttpPost]
    public async Task<IActionResult> Process([FromQuery] string mode = "success", CancellationToken ct = default)
    {
        mode = mode.ToLowerInvariant();
        if (mode is not ("success" or "slow" or "error"))
            return BadRequest(new { message = "Use success, slow ou error." });

        var traceId = Activity.Current?.TraceId.ToString();
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await checkout.ProcessAsync(mode, ct);
            return Ok(new
            {
                traceId,
                outcome = "completed",
                durationMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 2)
            });
        }
        catch (CheckoutException)
        {
            return StatusCode(500, new
            {
                traceId,
                outcome = "failed",
                message = "O checkout não pôde ser concluído. Use o Trace ID para investigar."
            });
        }
    }
}

