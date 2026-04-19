namespace BaashaAI.Application.Common.DTOs;

public record CallDto(
    Guid Id,
    Guid LeadId,
    string LeadName,
    string PhoneNumber,
    string Language,
    string Status,
    string? ExotelCallSid,
    DateTime? StartedAt,
    DateTime? EndedAt,
    int? DurationSeconds,
    int RetryCount,
    string? FailureReason,
    DateTime CreatedAt
);

public record CampaignStatsDto(
    Guid TenantId,
    int Total,
    int Pending,
    int Ringing,
    int InProgress,
    int Completed,
    int Failed,
    int NoAnswer,
    int Busy
);

public record StartCampaignRequest(
    Guid? UploadId   // null = all pending leads for the tenant
);

public record StartCampaignResponse(
    int QueuedCount,
    string Message
);
