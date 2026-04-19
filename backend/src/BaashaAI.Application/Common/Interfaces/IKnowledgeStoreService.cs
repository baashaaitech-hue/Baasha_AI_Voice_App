namespace BaashaAI.Application.Common.Interfaces;

public interface IKnowledgeStoreService
{
    Task<int> IndexDocumentAsync(Guid tenantId, Guid documentId, string text, CancellationToken ct = default);
    Task<List<string>> RetrieveChunksAsync(Guid tenantId, string query, int topK = 5, CancellationToken ct = default);
    Task DeleteDocumentAsync(Guid tenantId, Guid documentId, CancellationToken ct = default);
}
