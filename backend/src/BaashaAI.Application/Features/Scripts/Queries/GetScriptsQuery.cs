using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Scripts.Queries;

public record GetScriptsQuery(Guid TenantId) : IRequest<Result<List<ScriptDto>>>;

public class GetScriptsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetScriptsQuery, Result<List<ScriptDto>>>
{
    public async Task<Result<List<ScriptDto>>> Handle(GetScriptsQuery request, CancellationToken cancellationToken)
    {
        var scripts = await context.CallScripts
            .Where(s => s.TenantId == request.TenantId)
            .OrderByDescending(s => s.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return scripts.Select(s => new ScriptDto(
            s.Id, s.TenantId, s.Name, s.IntroText,
            s.GetFaqs().Select(f => new FaqEntryDto(f.Question, f.Answer)).ToList(),
            s.GetEscalationPhrases(),
            s.IsActive, s.Version, s.CreatedAt, s.UpdatedAt)).ToList();
    }
}
