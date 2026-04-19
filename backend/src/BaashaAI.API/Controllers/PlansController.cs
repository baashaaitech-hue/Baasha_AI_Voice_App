using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Features.Plans.Commands;
using BaashaAI.Application.Features.Plans.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
public sealed class PlansController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<PlanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetPlansQuery(activeOnly), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest();
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(PlanDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreatePlanRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreatePlanCommand(request), ct);
        return result.IsSuccess ? Created(string.Empty, result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(PlanDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlanRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdatePlanCommand(id, request), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
