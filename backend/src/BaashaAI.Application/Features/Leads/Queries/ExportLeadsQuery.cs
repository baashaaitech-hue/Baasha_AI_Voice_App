using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Leads.Queries;

public record ExportLeadsQuery(
    string? Status = null,
    string? Language = null,
    DateTime? DateFrom = null,
    DateTime? DateTo = null) : IRequest<Result<byte[]>>;

public class ExportLeadsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IExcelExportService excelExport)
    : IRequestHandler<ExportLeadsQuery, Result<byte[]>>
{
    public async Task<Result<byte[]>> Handle(ExportLeadsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = currentUser.TenantId;
        if (!tenantId.HasValue)
            return Result.Failure<byte[]>(Error.Forbidden);

        var query = context.Leads
            .Include(l => l.Upload)
            .Where(l => l.TenantId == tenantId.Value)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<LeadStatus>(request.Status, true, out var status))
            query = query.Where(l => l.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Language))
            query = query.Where(l => l.Language == request.Language);

        if (request.DateFrom.HasValue)
            query = query.Where(l => l.CreatedAt >= request.DateFrom.Value);

        if (request.DateTo.HasValue)
            query = query.Where(l => l.CreatedAt <= request.DateTo.Value.AddDays(1));

        var leads = await query.OrderByDescending(l => l.CreatedAt).ToListAsync(cancellationToken);

        var rows = leads.Select(l => new ExportRow(
            l.Name, l.PhoneNumber, l.Status.ToString(), l.Language,
            l.LeadScore?.ToString() ?? "-",
            l.TranscriptSnippet ?? "-",
            l.CalledAt?.ToString("yyyy-MM-dd HH:mm") ?? "-",
            l.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
            l.Upload?.FileName ?? "-")).ToList();

        var bytes = await excelExport.ExportLeadsAsync(rows);
        return Result.Success(bytes);
    }
}

public record ExportRow(
    string Name,
    string PhoneNumber,
    string Status,
    string Language,
    string LeadScore,
    string TranscriptSnippet,
    string CalledAt,
    string CreatedAt,
    string UploadFileName);
