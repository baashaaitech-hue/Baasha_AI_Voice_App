using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Tenants.Queries;

public record GetTenantsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    bool? IsActive = null) : IRequest<Result<PaginatedResult<TenantDto>>>;

public class GetTenantsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetTenantsQuery, Result<PaginatedResult<TenantDto>>>
{
    public async Task<Result<PaginatedResult<TenantDto>>> Handle(GetTenantsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Tenants
            .Include(t => t.Plan)
            .Include(t => t.Users)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(t =>
                t.Name.ToLower().Contains(search) ||
                t.ContactEmail.ToLower().Contains(search));
        }

        if (request.IsActive.HasValue)
            query = query.Where(t => t.IsActive == request.IsActive.Value);

        var total = await query.CountAsync(cancellationToken);

        var tenants = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = tenants.Select(t => new TenantDto(
            t.Id, t.Name, t.Slug, t.ContactEmail, t.ContactPhone, t.LogoUrl,
            t.PlanId, t.Plan.Name, t.Plan.PricePerMonth,
            t.DefaultLanguage, t.GetSupportedLanguages(),
            t.ConcurrencyLimit, t.IsActive, t.TrialEndsAt,
            t.Users.Count, t.CreatedAt)).ToList();

        return new PaginatedResult<TenantDto>(dtos, total, request.Page, request.PageSize);
    }
}
