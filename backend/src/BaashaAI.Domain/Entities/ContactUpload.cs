using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;

namespace BaashaAI.Domain.Entities;

public class ContactUpload : BaseTenantEntity
{
    public Guid UploadedByUserId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public int TotalRows { get; private set; }
    public int ProcessedRows { get; private set; }
    public int FailedRows { get; private set; }
    public UploadJobStatus Status { get; private set; } = UploadJobStatus.Pending;
    public string? ErrorSummaryJson { get; private set; }

    public ICollection<Lead> Leads { get; private set; } = [];

    private ContactUpload() { }

    public static ContactUpload Create(Guid tenantId, Guid userId, string fileName, int totalRows)
        => new()
        {
            TenantId = tenantId,
            UploadedByUserId = userId,
            FileName = fileName,
            TotalRows = totalRows,
            Status = UploadJobStatus.Pending
        };

    public void Start() { Status = UploadJobStatus.Processing; MarkUpdated(); }

    public void UpdateProgress(int processed, int failed) { ProcessedRows = processed; FailedRows = failed; MarkUpdated(); }

    public void Complete(int processed, int failed, List<string>? errors = null)
    {
        ProcessedRows = processed;
        FailedRows = failed;
        Status = (failed > 0 && processed < TotalRows) ? UploadJobStatus.PartialSuccess : UploadJobStatus.Completed;
        if (errors?.Count > 0)
            ErrorSummaryJson = System.Text.Json.JsonSerializer.Serialize(errors);
        MarkUpdated();
    }

    public void Fail(string error)
    {
        Status = UploadJobStatus.Failed;
        ErrorSummaryJson = System.Text.Json.JsonSerializer.Serialize(new[] { error });
        MarkUpdated();
    }
}
