using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Dashboard.Queries;

public record GetSuperAdminDashboardStatsQuery : IRequest<Result<SuperAdminDashboardStatsDto>>;

public class GetSuperAdminDashboardStatsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSuperAdminDashboardStatsQuery, Result<SuperAdminDashboardStatsDto>>
{
    public async Task<Result<SuperAdminDashboardStatsDto>> Handle(
        GetSuperAdminDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var totalTenants = await context.Tenants.CountAsync(cancellationToken);
        var activeTenants = await context.Tenants.CountAsync(t => t.IsActive, cancellationToken);
        var systemWideLeads = await context.Leads.CountAsync(cancellationToken);
        var systemWideUploads = await context.ContactUploads.CountAsync(cancellationToken);

        var planBreakdown = await context.PricingPlans
            .AsNoTracking()
            .Select(p => new PlanSummaryItem(
                p.Id,
                p.Name,
                context.Tenants.Count(t => t.PlanId == p.Id && t.IsActive)))
            .ToListAsync(cancellationToken);

        return new SuperAdminDashboardStatsDto(
            totalTenants,
            activeTenants,
            totalTenants - activeTenants,
            systemWideLeads,
            systemWideUploads,
            planBreakdown);
    }
}
