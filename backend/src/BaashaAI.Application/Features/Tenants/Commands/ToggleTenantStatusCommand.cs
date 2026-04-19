using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Tenants.Commands;

public record ToggleTenantStatusCommand(Guid TenantId, bool IsActive) : IRequest<Result>;

public class ToggleTenantStatusCommandHandler(IApplicationDbContext context)
    : IRequestHandler<ToggleTenantStatusCommand, Result>
{
    public async Task<Result> Handle(ToggleTenantStatusCommand request, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants.FindAsync([request.TenantId], cancellationToken);
        if (tenant is null) return Result.Failure(Error.NotFound);
        tenant.SetActive(request.IsActive);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
