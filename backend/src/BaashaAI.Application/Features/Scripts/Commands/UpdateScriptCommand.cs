using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Scripts.Commands;

public record UpdateScriptCommand(Guid ScriptId, Guid TenantId, UpdateScriptRequest Request) : IRequest<Result<ScriptDto>>;

public class UpdateScriptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateScriptCommand, Result<ScriptDto>>
{
    public async Task<Result<ScriptDto>> Handle(UpdateScriptCommand request, CancellationToken cancellationToken)
    {
        var script = await context.CallScripts
            .FirstOrDefaultAsync(s => s.Id == request.ScriptId && s.TenantId == request.TenantId, cancellationToken);

        if (script is null)
            return Result.Failure<ScriptDto>(new Error("Script.NotFound", "Script not found."));

        var r = request.Request;
        var faqs = r.Faqs.Select(f => new FaqEntry(f.Question, f.Answer)).ToList();
        script.Update(r.Name, r.IntroText, faqs, r.EscalationPhrases);

        await context.SaveChangesAsync(cancellationToken);

        return new ScriptDto(script.Id, script.TenantId, script.Name, script.IntroText,
            script.GetFaqs().Select(f => new FaqEntryDto(f.Question, f.Answer)).ToList(),
            script.GetEscalationPhrases(), script.IsActive, script.Version, script.CreatedAt, script.UpdatedAt);
    }
}
