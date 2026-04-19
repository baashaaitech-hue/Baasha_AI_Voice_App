using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Application.Features.Scripts.Commands;
using BaashaAI.Application.Features.Scripts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "ClientAdmin")]
public sealed class ScriptsController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<ScriptDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new GetScriptsQuery(currentUser.TenantId.Value), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ScriptDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateScriptRequest request, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new CreateScriptCommand(currentUser.TenantId.Value, request), ct);
        return result.IsSuccess ? Created(string.Empty, result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ScriptDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateScriptRequest request, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new UpdateScriptCommand(id, currentUser.TenantId.Value, request), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new DeleteScriptCommand(id, currentUser.TenantId.Value), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
