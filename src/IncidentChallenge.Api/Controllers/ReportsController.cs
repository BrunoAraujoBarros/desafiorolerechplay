using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IncidentChallenge.Api.Data;

namespace IncidentChallenge.Api.Controllers;

[ApiController]
[Route("api/incidents/reports")]
public sealed class ReportsController(ChallengeDbContext db) : ControllerBase
{
    /// <summary>Calcula quantidade, total e ticket médio dos pedidos por status.</summary>
    /// <param name="take">Quantidade de pedidos analisados.</param>
    /// <param name="ct">Token de cancelamento.</param>
    [HttpGet("status-summary")]
    public async Task<IActionResult> StatusSummary(
        [FromQuery] int take = 250000,
        CancellationToken ct = default)
    {
        take = Math.Clamp(take, 1000, 500000);
        var stopwatch = Stopwatch.StartNew();

        var orders = await db.Orders
            .AsNoTracking()
            .OrderBy(order => order.Id)
            .Take(take)
            .Select(order => new { order.Status, order.Total })
            .ToListAsync(ct);

        var summary = orders
            .GroupBy(order => order.Status)
            .Select(group => new
            {
                status = group.Key,
                orders = group.Count(),
                total = group.Sum(order => order.Total),
                averageTicket = Math.Round(group.Average(order => order.Total), 2)
            })
            .OrderBy(item => item.status)
            .ToList();

        stopwatch.Stop();
        return Ok(new
        {
            analyzedOrders = take,
            durationMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 2),
            summary
        });
    }
}

