using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Dashboard.Queries;

public record GetDashboardStatsQuery : IRequest<Result<DashboardStatsDto>>;

public class GetDashboardStatsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<GetDashboardStatsQuery, Result<DashboardStatsDto>>
{
    public async Task<Result<DashboardStatsDto>> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = currentUser.TenantId;
        if (!tenantId.HasValue)
            return Result.Failure<DashboardStatsDto>(Error.Forbidden);

        var totalLeads = await context.Leads
            .CountAsync(l => l.TenantId == tenantId.Value, cancellationToken);

        var failedLeads = await context.Leads
            .CountAsync(l => l.TenantId == tenantId.Value && l.Status == LeadStatus.Failed, cancellationToken);

        var totalUploads = await context.ContactUploads
            .CountAsync(u => u.TenantId == tenantId.Value, cancellationToken);

        var processingUploads = await context.ContactUploads
            .CountAsync(u => u.TenantId == tenantId.Value && u.Status == UploadJobStatus.Processing, cancellationToken);

        var recentUploads = await context.ContactUploads
            .Where(u => u.TenantId == tenantId.Value)
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var uploadDtos = recentUploads.Select(u => new ContactUploadDto(
            u.Id, u.FileName, u.TotalRows, u.ProcessedRows, u.FailedRows,
            u.Status.ToString(), u.CreatedAt)).ToList();

        return new DashboardStatsDto(totalLeads, totalUploads, processingUploads, failedLeads, uploadDtos);
    }
}
