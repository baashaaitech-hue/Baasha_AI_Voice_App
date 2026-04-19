using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Leads.Queries;

public record GetLeadsQuery(
    int Page = 1,
    int PageSize = 20,
    string? Status = null,
    string? Language = null,
    DateTime? DateFrom = null,
    DateTime? DateTo = null,
    string? Search = null) : IRequest<Result<PaginatedResult<LeadDto>>>;

public class GetLeadsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<GetLeadsQuery, Result<PaginatedResult<LeadDto>>>
{
    public async Task<Result<PaginatedResult<LeadDto>>> Handle(GetLeadsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = currentUser.TenantId;
        if (!tenantId.HasValue)
            return Result.Failure<PaginatedResult<LeadDto>>(Error.Forbidden);

        var query = context.Leads
            .Include(l => l.Upload)
            .Where(l => l.TenantId == tenantId.Value)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(l => l.Name.ToLower().Contains(s) || l.PhoneNumber.Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<LeadStatus>(request.Status, true, out var status))
            query = query.Where(l => l.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Language))
            query = query.Where(l => l.Language == request.Language);

        if (request.DateFrom.HasValue)
            query = query.Where(l => l.CreatedAt >= request.DateFrom.Value);

        if (request.DateTo.HasValue)
            query = query.Where(l => l.CreatedAt <= request.DateTo.Value.AddDays(1));

        var total = await query.CountAsync(cancellationToken);

        var leads = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = leads.Select(l => new LeadDto(
            l.Id, l.Name, l.PhoneNumber,
            l.Status.ToString(), l.Language,
            l.LeadScore, l.TranscriptSnippet, l.CalledAt,
            l.CreatedAt, l.Upload?.FileName ?? string.Empty)).ToList();

        return new PaginatedResult<LeadDto>(dtos, total, request.Page, request.PageSize);
    }
}
