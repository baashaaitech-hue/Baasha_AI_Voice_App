using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.KnowledgeBase.Queries;

public record GetKnowledgeDocumentsQuery(Guid TenantId) : IRequest<Result<List<KnowledgeDocumentDto>>>;

public class GetKnowledgeDocumentsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetKnowledgeDocumentsQuery, Result<List<KnowledgeDocumentDto>>>
{
    public async Task<Result<List<KnowledgeDocumentDto>>> Handle(
        GetKnowledgeDocumentsQuery request, CancellationToken cancellationToken)
    {
        var docs = await context.KnowledgeDocuments
            .Where(d => d.TenantId == request.TenantId)
            .OrderByDescending(d => d.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return docs.Select(d => new KnowledgeDocumentDto(
            d.Id, d.FileName, d.FileType, d.FileSizeBytes,
            d.Status, d.ChunkCount, d.ErrorMessage, d.CreatedAt)).ToList();
    }
}
