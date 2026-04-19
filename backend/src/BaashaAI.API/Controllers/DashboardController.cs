using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Features.Dashboard.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class DashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet("stats")]
    [ProducesResponseType(typeof(DashboardStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats(CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetDashboardStatsQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : StatusCode(403, result.Error);
    }

    [HttpGet("superadmin-stats")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(SuperAdminDashboardStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSuperAdminStats(CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetSuperAdminDashboardStatsQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : StatusCode(500, result.Error);
    }
}
