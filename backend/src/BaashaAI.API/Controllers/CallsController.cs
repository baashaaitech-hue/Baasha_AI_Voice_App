using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Application.Features.Calls.Commands;
using BaashaAI.Application.Features.Calls.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "ClientAdmin")]
public sealed class CallsController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<CallDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? uploadId, [FromQuery] int page = 1, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new GetCallsQuery(currentUser.TenantId.Value, uploadId, page), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(CampaignStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats([FromQuery] Guid? uploadId, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new GetCampaignStatsQuery(currentUser.TenantId.Value, uploadId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("start-campaign")]
    [ProducesResponseType(typeof(StartCampaignResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> StartCampaign([FromBody] StartCampaignRequest request, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new StartCampaignCommand(currentUser.TenantId.Value, request.UploadId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
