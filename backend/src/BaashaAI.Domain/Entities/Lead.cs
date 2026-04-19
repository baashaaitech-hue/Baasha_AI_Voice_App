using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;

namespace BaashaAI.Domain.Entities;

public class Lead : BaseTenantEntity
{
    public Guid ContactUploadId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public LeadStatus Status { get; private set; } = LeadStatus.Queued;
    public string Language { get; private set; } = "en";
    public int? LeadScore { get; private set; }
    public string? TranscriptSnippet { get; private set; }
    public DateTime? CalledAt { get; private set; }

    public ContactUpload Upload { get; private set; } = null!;

    private Lead() { }

    public static Lead Create(Guid tenantId, Guid uploadId, string name, string phoneNumber, string language = "en")
        => new()
        {
            TenantId = tenantId,
            ContactUploadId = uploadId,
            Name = name,
            PhoneNumber = phoneNumber,
            Language = language,
            Status = LeadStatus.Queued
        };

    public void UpdateStatus(LeadStatus status) { Status = status; MarkUpdated(); }

    public void SetCallResult(int score, string? transcript, DateTime calledAt)
    {
        LeadScore = score;
        TranscriptSnippet = transcript;
        CalledAt = calledAt;
        Status = LeadStatus.Completed;
        MarkUpdated();
    }
}
