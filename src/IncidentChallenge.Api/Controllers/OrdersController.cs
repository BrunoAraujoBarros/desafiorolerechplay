using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IncidentChallenge.Api.Data;

namespace IncidentChallenge.Api.Controllers;

[ApiController]
[Route("api/incidents/orders")]
public sealed class OrdersController(ChallengeDbContext db) : ControllerBase
{
    /// <summary>Pesquisa os pedidos mais recentes de um cliente.</summary>
    /// <param name="customerId">Cliente pesquisado.</param>
    /// <param name="ct">Token de cancelamento.</param>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] int customerId = 4589, CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();

        var orders = await db.Orders
            .AsNoTracking()
            .Where(order => order.CustomerId + 0 == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .Take(100)
            .Select(order => new
            {
                order.Id,
                order.CustomerId,
                order.Status,
                order.Total,
                order.CreatedAt
            })
            .ToListAsync(ct);

        stopwatch.Stop();
        return Ok(new
        {
            customerId,
            recordsReturned = orders.Count,
            durationMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 2),
            orders
        });
    }

    /// <summary>Lista uma página do histórico global de pedidos.</summary>
    /// <param name="page">Página solicitada.</param>
    /// <param name="pageSize">Quantidade de registros.</param>
    /// <param name="ct">Token de cancelamento.</param>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 8000,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        page = Math.Clamp(page, 1, 10000);
        pageSize = Math.Clamp(pageSize, 10, 100);
        var stopwatch = Stopwatch.StartNew();

        var orders = await db.Orders
            .AsNoTracking()
            .OrderBy(order => order.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(order => new
            {
                order.Id,
                order.Status,
                order.Total,
                order.CreatedAt
            })
            .ToListAsync(ct);

        stopwatch.Stop();
        return Ok(new
        {
            page,
            pageSize,
            recordsReturned = orders.Count,
            durationMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 2),
            orders
        });
    }
}

