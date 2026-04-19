namespace BaashaAI.Application.Common.DTOs;

public record SuperAdminDashboardStatsDto(
    int TotalTenants,
    int ActiveTenants,
    int InactiveTenants,
    int SystemWideLeads,
    int SystemWideUploads,
    List<PlanSummaryItem> PlanBreakdown);

public record PlanSummaryItem(Guid PlanId, string PlanName, int TenantCount);
