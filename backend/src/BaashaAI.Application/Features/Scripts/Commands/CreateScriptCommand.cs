using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Scripts.Commands;

public record CreateScriptCommand(Guid TenantId, CreateScriptRequest Request) : IRequest<Result<ScriptDto>>;

public class CreateScriptCommandValidator : AbstractValidator<CreateScriptCommand>
{
    public CreateScriptCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.IntroText).NotEmpty().MaximumLength(2000);
    }
}

public class CreateScriptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateScriptCommand, Result<ScriptDto>>
{
    public async Task<Result<ScriptDto>> Handle(CreateScriptCommand request, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == request.TenantId && t.IsActive, cancellationToken);

        if (tenant is null)
            return Result.Failure<ScriptDto>(new Error("Script.TenantNotFound", "Tenant not found."));

        var existingCount = await context.CallScripts
            .CountAsync(s => s.TenantId == request.TenantId, cancellationToken);

        if (existingCount >= tenant.Plan.MaxScriptVersions)
            return Result.Failure<ScriptDto>(new Error("Script.LimitReached",
                $"Your plan allows a maximum of {tenant.Plan.MaxScriptVersions} script version(s)."));

        var r = request.Request;
        var faqs = r.Faqs.Select(f => new FaqEntry(f.Question, f.Answer)).ToList();
        var script = CallScript.Create(request.TenantId, r.Name, r.IntroText, faqs, r.EscalationPhrases, existingCount + 1);

        context.CallScripts.Add(script);
        await context.SaveChangesAsync(cancellationToken);

        return new ScriptDto(script.Id, script.TenantId, script.Name, script.IntroText,
            script.GetFaqs().Select(f => new FaqEntryDto(f.Question, f.Answer)).ToList(),
            script.GetEscalationPhrases(), script.IsActive, script.Version, script.CreatedAt, script.UpdatedAt);
    }
}
