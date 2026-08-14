using Microsoft.AspNetCore.Mvc;

namespace IncidentChallenge.Api.Controllers;

[ApiController]
[Route("api/incidents/logs")]
public sealed class LogsController(ILogger<LogsController> logger) : ControllerBase
{
    /// <summary>Reproduz o log recebido durante o incidente de pagamento.</summary>
    [HttpPost("payment-failure")]
    public IActionResult PaymentFailure()
    {
        logger.LogError("Erro ao processar pedido");
        return StatusCode(500, new { message = "Erro ao processar pedido" });
    }
}
