using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Application.Features.KnowledgeBase.Commands;
using BaashaAI.Application.Features.KnowledgeBase.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaashaAI.API.Controllers;

[ApiController]
[Route("api/knowledge-base")]
[Authorize(Roles = "ClientAdmin")]
public sealed class KnowledgeBaseController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".txt", ".docx" };

    [HttpGet]
    [ProducesResponseType(typeof(List<KnowledgeDocumentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new GetKnowledgeDocumentsQuery(currentUser.TenantId.Value), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(20 * 1024 * 1024)] // 20MB
    [ProducesResponseType(typeof(object), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue || !currentUser.UserId.HasValue) return Forbid();

        if (file is null || file.Length == 0)
            return BadRequest(new { message = "No file provided." });

        var ext = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(ext))
            return BadRequest(new { message = "Only PDF, TXT, and DOCX files are supported." });

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);

        var fileType = ext.TrimStart('.').ToLowerInvariant();
        var result = await mediator.Send(new UploadKnowledgeDocumentCommand(
            currentUser.TenantId.Value,
            currentUser.UserId.Value,
            ms.ToArray(),
            file.FileName,
            fileType), ct);

        return result.IsSuccess
            ? Accepted(new { documentId = result.Value })
            : BadRequest(new { message = result.Error.Description });
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
    {
        if (!currentUser.TenantId.HasValue) return Forbid();
        var result = await mediator.Send(new DeleteKnowledgeDocumentCommand(id, currentUser.TenantId.Value), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
