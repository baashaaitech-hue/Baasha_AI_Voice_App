using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BaashaAI.Application.Features.KnowledgeBase.Commands;

public record UploadKnowledgeDocumentCommand(
    Guid TenantId,
    Guid UserId,
    byte[] Content,
    string FileName,
    string FileType) : IRequest<Result<Guid>>;

public class UploadKnowledgeDocumentCommandHandler(
    IApplicationDbContext context,
    IKnowledgeStoreService knowledgeStore,
    IDocumentTextExtractor textExtractor,
    ILogger<UploadKnowledgeDocumentCommandHandler> logger)
    : IRequestHandler<UploadKnowledgeDocumentCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(UploadKnowledgeDocumentCommand request, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == request.TenantId && t.IsActive, cancellationToken);

        if (tenant is null)
            return Result.Failure<Guid>(new Error("KB.TenantNotFound", "Tenant not found."));

        if (!tenant.Plan.IncludesRAG)
            return Result.Failure<Guid>(new Error("KB.NotIncluded",
                "Your current plan does not include Knowledge Base. Please upgrade."));

        var existingCount = await context.KnowledgeDocuments
            .CountAsync(d => d.TenantId == request.TenantId && d.Status != "Failed", cancellationToken);

        if (existingCount >= tenant.Plan.MaxKBDocuments)
            return Result.Failure<Guid>(new Error("KB.LimitReached",
                $"Your plan allows a maximum of {tenant.Plan.MaxKBDocuments} document(s)."));

        if (!textExtractor.IsSupported(request.FileType))
            return Result.Failure<Guid>(new Error("KB.UnsupportedType",
                $"File type '{request.FileType}' is not supported. Use PDF, TXT, or DOCX."));

        var doc = KnowledgeDocument.Create(
            request.TenantId, request.UserId,
            request.FileName, request.FileType, request.Content.Length);

        context.KnowledgeDocuments.Add(doc);
        await context.SaveChangesAsync(cancellationToken);

        // Fire-and-forget indexing
        _ = Task.Run(async () =>
        {
            try
            {
                var text = await textExtractor.ExtractTextAsync(request.Content, request.FileType);
                var chunkCount = await knowledgeStore.IndexDocumentAsync(request.TenantId, doc.Id, text);
                doc.MarkIndexed(chunkCount);
                await context.SaveChangesAsync(default);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to index document {DocumentId}", doc.Id);
                doc.MarkFailed(ex.Message);
                await context.SaveChangesAsync(default);
            }
        });

        return doc.Id;
    }
}
