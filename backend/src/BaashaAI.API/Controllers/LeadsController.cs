using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Features.Leads.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class LeadsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<LeadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null,
        [FromQuery] string? language = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetLeadsQuery(page, pageSize, status, language, dateFrom, dateTo, search), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("export")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Export(
        [FromQuery] string? status = null,
        [FromQuery] string? language = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new ExportLeadsQuery(status, language, dateFrom, dateTo), ct);

        if (!result.IsSuccess)
            return BadRequest(result.Error);

        var fileName = $"leads-export-{DateTime.UtcNow:yyyyMMdd-HHmm}.xlsx";
        return File(result.Value,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }
}
