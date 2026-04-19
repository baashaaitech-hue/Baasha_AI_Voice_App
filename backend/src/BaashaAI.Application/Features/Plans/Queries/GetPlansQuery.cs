using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Plans.Queries;

public record GetPlansQuery(bool ActiveOnly = true) : IRequest<Result<List<PlanDto>>>;

public class GetPlansQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPlansQuery, Result<List<PlanDto>>>
{
    public async Task<Result<List<PlanDto>>> Handle(GetPlansQuery request, CancellationToken cancellationToken)
    {
        var query = context.PricingPlans.AsNoTracking();
        if (request.ActiveOnly) query = query.Where(p => p.IsActive);

        var plans = await query.OrderBy(p => p.SortOrder).ToListAsync(cancellationToken);

        return plans.Select(p => new PlanDto(
            p.Id, p.Name, p.Description, p.PricePerMonth,
            p.MaxConcurrentCalls, p.MaxLeadsPerMonth, p.MaxUsers,
            p.GetFeatures(), p.IsActive, p.SortOrder,
            p.IncludesRAG, p.MaxKBDocuments, p.MaxScriptVersions)).ToList();
    }
}
