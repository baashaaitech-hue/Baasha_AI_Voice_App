using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Calls.Queries;

public record GetCallsQuery(Guid TenantId, Guid? UploadId = null, int Page = 1, int PageSize = 50) : IRequest<Result<List<CallDto>>>;

public class GetCallsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetCallsQuery, Result<List<CallDto>>>
{
    public async Task<Result<List<CallDto>>> Handle(GetCallsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Calls
            .Include(c => c.Lead)
            .Where(c => c.TenantId == request.TenantId);

        if (request.UploadId.HasValue)
            query = query.Where(c => c.Lead.ContactUploadId == request.UploadId.Value);

        var calls = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CallDto(
                c.Id,
                c.LeadId,
                c.Lead.Name,
                c.PhoneNumber,
                c.Language,
                c.Status.ToString(),
                c.ExotelCallSid,
                c.StartedAt,
                c.EndedAt,
                c.DurationSeconds,
                c.RetryCount,
                c.FailureReason,
                c.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result<List<CallDto>>.Success(calls);
    }
}
