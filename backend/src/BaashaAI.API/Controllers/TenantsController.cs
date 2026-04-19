using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Features.Tenants.Commands;
using BaashaAI.Application.Features.Tenants.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public sealed class TenantsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<TenantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetTenantsQuery(page, pageSize, search, isActive), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateTenantResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateTenantRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateTenantCommand(request), ct);
        if (!result.IsSuccess) return BadRequest(new { message = result.Error.Description });
        return CreatedAtAction(nameof(GetAll), new { id = result.Value.Tenant.Id }, result.Value);
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ToggleStatus(Guid id, [FromBody] bool isActive, CancellationToken ct)
    {
        var result = await mediator.Send(new ToggleTenantStatusCommand(id, isActive), ct);
        return result.IsSuccess ? NoContent() : NotFound(new { message = result.Error.Description });
    }
}
