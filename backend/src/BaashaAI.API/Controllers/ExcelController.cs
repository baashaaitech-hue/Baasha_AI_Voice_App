using BaashaAI.Application.Features.Excel.Commands;
using BaashaAI.Application.Features.Excel.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "ClientAdmin,User")]
public sealed class ExcelController(IMediator mediator) : ControllerBase
{
    [HttpPost("upload")]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10MB
    [ProducesResponseType(typeof(object), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(
        IFormFile file,
        [FromQuery] string language = "en",
        CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "No file provided." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".xlsx")
            return BadRequest(new { message = "Only .xlsx files are supported." });

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);

        var result = await mediator.Send(
            new UploadExcelCommand(ms.ToArray(), file.FileName, language), ct);

        if (!result.IsSuccess)
            return BadRequest(new { message = result.Error.Description });

        return Accepted(new { jobId = result.Value });
    }

    [HttpGet("template")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTemplate(CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetExcelTemplateQuery(), ct);
        if (!result.IsSuccess) return StatusCode(500);
        return File(result.Value,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "contacts_template.xlsx");
    }
}
