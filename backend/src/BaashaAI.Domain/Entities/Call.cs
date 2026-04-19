using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;

namespace BaashaAI.Domain.Entities;

public class Call : BaseTenantEntity
{
    public Guid LeadId { get; private set; }
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Language { get; private set; } = "en";
    public CallStatus Status { get; private set; } = CallStatus.Pending;
    public string? ExotelCallSid { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public int? DurationSeconds { get; private set; }
    public int RetryCount { get; private set; }
    public string? FailureReason { get; private set; }

    public Lead Lead { get; private set; } = null!;

    private Call() { }

    public static Call Create(Guid tenantId, Guid leadId, string phoneNumber, string language = "en")
        => new()
        {
            TenantId = tenantId,
            LeadId = leadId,
            PhoneNumber = phoneNumber,
            Language = language,
            Status = CallStatus.Pending,
            RetryCount = 0
        };

    public void MarkRinging(string exotelCallSid)
    {
        ExotelCallSid = exotelCallSid;
        Status = CallStatus.Ringing;
        StartedAt = DateTime.UtcNow;
        MarkUpdated();
    }

    public void MarkInProgress()
    {
        Status = CallStatus.InProgress;
        MarkUpdated();
    }

    public void MarkCompleted(int? durationSeconds)
    {
        Status = CallStatus.Completed;
        EndedAt = DateTime.UtcNow;
        DurationSeconds = durationSeconds;
        MarkUpdated();
    }

    public void MarkFailed(string? reason)
    {
        Status = CallStatus.Failed;
        EndedAt = DateTime.UtcNow;
        FailureReason = reason;
        MarkUpdated();
    }

    public void MarkNoAnswer()
    {
        Status = CallStatus.NoAnswer;
        EndedAt = DateTime.UtcNow;
        MarkUpdated();
    }

    public void MarkBusy()
    {
        Status = CallStatus.Busy;
        EndedAt = DateTime.UtcNow;
        MarkUpdated();
    }

    public void IncrementRetry()
    {
        RetryCount++;
        Status = CallStatus.Pending;
        ExotelCallSid = null;
        StartedAt = null;
        EndedAt = null;
        MarkUpdated();
    }
}
