using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Users.Commands;

public record DeleteUserCommand(Guid UserId, Guid? CallerTenantId, bool CallerIsSuperAdmin)
    : IRequest<Result>;

public class DeleteUserCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteUserCommand, Result>
{
    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
            return Result.Failure(new Error("User.NotFound", "User not found."));

        if (user.Role == UserRole.SuperAdmin)
            return Result.Failure(new Error("User.CannotDeleteSuperAdmin", "SuperAdmin accounts cannot be deleted."));

        if (!request.CallerIsSuperAdmin)
        {
            if (user.TenantId != request.CallerTenantId)
                return Result.Failure(Error.Forbidden);
        }

        context.Users.Remove(user);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
