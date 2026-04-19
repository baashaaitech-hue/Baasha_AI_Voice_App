using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController(
    ApplicationDbContext dbContext,
    IRedisConnectionFactory redis,
    ILogger<HealthController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var checks = new Dictionary<string, object>();

        // SQL Server check — CanConnectAsync just opens/closes a connection, no write needed
        try
        {
            var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
            checks["database"] = new { status = canConnect ? "healthy" : "unhealthy" };
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database health check failed.");
            checks["database"] = new { status = "unhealthy", error = ex.Message };
        }

        // Redis check
        var redisPing = await redis.PingAsync();
        checks["redis"] = new { status = redisPing ? "healthy" : "unhealthy" };

        var allHealthy = checks.Values
            .Cast<dynamic>()
            .All(c => c.status == "healthy");

        var result = new
        {
            status = allHealthy ? "healthy" : "degraded",
            timestamp = DateTime.UtcNow,
            version = "1.0.0",
            checks
        };

        return allHealthy ? Ok(result) : StatusCode(503, result);
    }
}
