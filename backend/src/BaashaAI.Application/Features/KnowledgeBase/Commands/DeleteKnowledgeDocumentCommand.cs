using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.KnowledgeBase.Commands;

public record DeleteKnowledgeDocumentCommand(Guid DocumentId, Guid TenantId) : IRequest<Result>;

public class DeleteKnowledgeDocumentCommandHandler(
    IApplicationDbContext context,
    IKnowledgeStoreService knowledgeStore)
    : IRequestHandler<DeleteKnowledgeDocumentCommand, Result>
{
    public async Task<Result> Handle(DeleteKnowledgeDocumentCommand request, CancellationToken cancellationToken)
    {
        var doc = await context.KnowledgeDocuments
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId && d.TenantId == request.TenantId, cancellationToken);

        if (doc is null)
            return Result.Failure(new Error("KB.NotFound", "Document not found."));

        await knowledgeStore.DeleteDocumentAsync(request.TenantId, request.DocumentId, cancellationToken);

        context.KnowledgeDocuments.Remove(doc);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
