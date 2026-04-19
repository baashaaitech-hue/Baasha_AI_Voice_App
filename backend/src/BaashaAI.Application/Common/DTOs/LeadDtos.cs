namespace BaashaAI.Application.Common.DTOs;

public record LeadDto(
    Guid Id,
    string Name,
    string PhoneNumber,
    string Status,
    string Language,
    int? LeadScore,
    string? TranscriptSnippet,
    DateTime? CalledAt,
    DateTime CreatedAt,
    string UploadFileName);

public record ContactUploadDto(
    Guid Id,
    string FileName,
    int TotalRows,
    int ProcessedRows,
    int FailedRows,
    string Status,
    DateTime CreatedAt);

public record DashboardStatsDto(
    int TotalLeads,
    int TotalUploads,
    int ProcessingUploads,
    int FailedLeads,
    List<ContactUploadDto> RecentUploads);

public record ParseProgressDto(
    string JobId,
    int Percent,
    int Processed,
    int Total,
    List<string> Errors,
    string Status);
