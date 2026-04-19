using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Users.Queries;

public record GetUsersQuery(Guid TenantId) : IRequest<Result<List<TenantUserDto>>>;

public class GetUsersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetUsersQuery, Result<List<TenantUserDto>>>
{
    public async Task<Result<List<TenantUserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await context.Users
            .Where(u => u.TenantId == request.TenantId && u.IsActive)
            .OrderBy(u => u.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return users.Select(u => new TenantUserDto(
            u.Id, u.Email, u.FirstName, u.LastName, u.FullName,
            u.Role.ToString(), u.IsActive, u.LastLoginAt, u.CreatedAt)).ToList();
    }
}
