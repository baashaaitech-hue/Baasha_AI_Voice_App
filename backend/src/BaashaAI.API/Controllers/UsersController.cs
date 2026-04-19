using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Application.Features.Users.Commands;
using BaashaAI.Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,ClientAdmin")]
public sealed class UsersController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<TenantUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? tenantId, CancellationToken ct = default)
    {
        var effectiveTenantId = currentUser.Roles.Contains("SuperAdmin")
            ? (tenantId ?? Guid.Empty)
            : currentUser.TenantId;

        if (!effectiveTenantId.HasValue || effectiveTenantId == Guid.Empty)
            return BadRequest(new { message = "tenantId is required." });

        var result = await mediator.Send(new GetUsersQuery(effectiveTenantId.Value), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct = default)
    {
        // ClientAdmin can only create users in their own tenant
        if (!currentUser.Roles.Contains("SuperAdmin") && request.TenantId != currentUser.TenantId)
            return Forbid();

        var result = await mediator.Send(new CreateUserCommand(request), ct);
        return result.IsSuccess ? Created(string.Empty, result.Value) : BadRequest(result.Error);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
    {
        var isSuperAdmin = currentUser.Roles.Contains("SuperAdmin");
        var result = await mediator.Send(new DeleteUserCommand(id, currentUser.TenantId, isSuperAdmin), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
