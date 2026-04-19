using BaashaAI.Application.Features.Calls.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

/// <summary>
/// Receives webhook callbacks from Exotel for call status updates.
/// No authentication — Exotel posts here. Validated by matching CallSid.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class WebhookController(IMediator mediator, ILogger<WebhookController> logger) : ControllerBase
{
    /// <summary>
    /// Exotel posts form-encoded data:
    ///   CallSid, Status, Duration, From, To, Direction, RecordingUrl, etc.
    /// </summary>
    [HttpPost("exotel")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> ExotelCallback(
        [FromForm] string? CallSid,
        [FromForm] string? Status,
        [FromForm] string? Duration,
        CancellationToken ct = default)
    {
        logger.LogInformation("Exotel webhook: CallSid={Sid}, Status={Status}, Duration={Dur}",
            CallSid, Status, Duration);

        if (string.IsNullOrWhiteSpace(CallSid) || string.IsNullOrWhiteSpace(Status))
        {
            logger.LogWarning("Exotel webhook missing CallSid or Status");
            return Ok(); // Always 200 to Exotel
        }

        var result = await mediator.Send(
            new HandleExotelWebhookCommand(CallSid, Status, Duration), ct);

        if (!result.IsSuccess)
            logger.LogError("Webhook handler error: {Error}", result.Error);

        return Ok(); // Always return 200 to Exotel
    }

    /// <summary>Health check endpoint Exotel may GET to verify URL.</summary>
    [HttpGet("exotel")]
    public IActionResult ExotelCallbackGet() => Ok("Baasha AI webhook ready.");
}
