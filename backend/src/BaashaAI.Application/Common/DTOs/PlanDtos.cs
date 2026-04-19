namespace BaashaAI.Application.Common.DTOs;

public record PlanDto(
    Guid Id,
    string Name,
    string Description,
    decimal PricePerMonth,
    int MaxConcurrentCalls,
    int MaxLeadsPerMonth,
    int MaxUsers,
    List<string> Features,
    bool IsActive,
    int SortOrder,
    bool IncludesRAG,
    int MaxKBDocuments,
    int MaxScriptVersions);

public record CreatePlanRequest(
    string Name,
    string Description,
    decimal PricePerMonth,
    int MaxConcurrentCalls,
    int MaxLeadsPerMonth,
    int MaxUsers,
    List<string> Features,
    int SortOrder,
    bool IncludesRAG = false,
    int MaxKBDocuments = 0,
    int MaxScriptVersions = 1);

public record UpdatePlanRequest(
    string Name,
    string Description,
    decimal PricePerMonth,
    int MaxConcurrentCalls,
    int MaxLeadsPerMonth,
    int MaxUsers,
    List<string> Features,
    bool IncludesRAG = false,
    int MaxKBDocuments = 0,
    int MaxScriptVersions = 1);
