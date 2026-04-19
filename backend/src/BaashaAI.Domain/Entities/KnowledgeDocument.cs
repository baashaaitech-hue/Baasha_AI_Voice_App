using BaashaAI.Domain.Common;

namespace BaashaAI.Domain.Entities;

public class KnowledgeDocument : BaseEntity
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public Guid UploadedByUserId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string FileType { get; private set; } = string.Empty;
    public long FileSizeBytes { get; private set; }
    public string Status { get; private set; } = "Processing";
    public int ChunkCount { get; private set; }
    public string? ErrorMessage { get; private set; }

    private KnowledgeDocument() { }

    public static KnowledgeDocument Create(
        Guid tenantId,
        Guid uploadedByUserId,
        string fileName,
        string fileType,
        long fileSizeBytes)
    {
        return new KnowledgeDocument
        {
            TenantId = tenantId,
            UploadedByUserId = uploadedByUserId,
            FileName = fileName,
            FileType = fileType,
            FileSizeBytes = fileSizeBytes,
            Status = "Processing"
        };
    }

    public void MarkIndexed(int chunkCount)
    {
        Status = "Indexed";
        ChunkCount = chunkCount;
        ErrorMessage = null;
        MarkUpdated();
    }

    public void MarkFailed(string error)
    {
        Status = "Failed";
        ErrorMessage = error;
        MarkUpdated();
    }
}
