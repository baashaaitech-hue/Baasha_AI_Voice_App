namespace BaashaAI.Application.Common.DTOs;

public record TenantDto(
    Guid Id,
    string Name,
    string Slug,
    string ContactEmail,
    string ContactPhone,
    string? LogoUrl,
    Guid PlanId,
    string PlanName,
    decimal PlanPrice,
    string DefaultLanguage,
    List<string> SupportedLanguages,
    int ConcurrencyLimit,
    bool IsActive,
    DateTime? TrialEndsAt,
    int UserCount,
    DateTime CreatedAt);

public record CreateTenantRequest(
    string Name,
    string ContactEmail,
    string ContactPhone,
    Guid PlanId,
    string DefaultLanguage,
    List<string> SupportedLanguages,
    int ConcurrencyLimit,
    string AdminFirstName,
    string AdminLastName,
    DateTime? TrialEndsAt,
    string? LogoUrl = null);

public record CreateTenantResponse(
    TenantDto Tenant,
    string AdminEmail,
    string AdminTemporaryPassword);

public record UpdateTenantRequest(
    string Name,
    string ContactEmail,
    string ContactPhone,
    Guid PlanId,
    string DefaultLanguage,
    List<string> SupportedLanguages,
    int ConcurrencyLimit,
    string? LogoUrl);
