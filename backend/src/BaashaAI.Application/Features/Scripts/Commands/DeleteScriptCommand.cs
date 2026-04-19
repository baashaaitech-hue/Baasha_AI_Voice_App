using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Scripts.Commands;

public record DeleteScriptCommand(Guid ScriptId, Guid TenantId) : IRequest<Result>;

public class DeleteScriptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteScriptCommand, Result>
{
    public async Task<Result> Handle(DeleteScriptCommand request, CancellationToken cancellationToken)
    {
        var script = await context.CallScripts
            .FirstOrDefaultAsync(s => s.Id == request.ScriptId && s.TenantId == request.TenantId, cancellationToken);

        if (script is null)
            return Result.Failure(new Error("Script.NotFound", "Script not found."));

        context.CallScripts.Remove(script);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
