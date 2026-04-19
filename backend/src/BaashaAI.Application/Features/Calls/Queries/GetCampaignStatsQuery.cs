using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Calls.Queries;

public record GetCampaignStatsQuery(Guid TenantId, Guid? UploadId = null) : IRequest<Result<CampaignStatsDto>>;

public class GetCampaignStatsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetCampaignStatsQuery, Result<CampaignStatsDto>>
{
    public async Task<Result<CampaignStatsDto>> Handle(GetCampaignStatsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Calls
            .Include(c => c.Lead)
            .Where(c => c.TenantId == request.TenantId);

        if (request.UploadId.HasValue)
            query = query.Where(c => c.Lead.ContactUploadId == request.UploadId.Value);

        var groups = await query
            .GroupBy(c => c.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        int Get(CallStatus s) => groups.FirstOrDefault(g => g.Status == s)?.Count ?? 0;
        int total = groups.Sum(g => g.Count);

        var stats = new CampaignStatsDto(
            request.TenantId,
            total,
            Get(CallStatus.Pending),
            Get(CallStatus.Ringing),
            Get(CallStatus.InProgress),
            Get(CallStatus.Completed),
            Get(CallStatus.Failed),
            Get(CallStatus.NoAnswer),
            Get(CallStatus.Busy)
        );

        return Result<CampaignStatsDto>.Success(stats);
    }
}
