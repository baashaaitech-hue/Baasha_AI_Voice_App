using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken) : IRequest<Result<AuthResponse>>;

public class RefreshTokenCommandHandler(
    IApplicationDbContext context,
    IJwtService jwtService) : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = await jwtService.ValidateRefreshTokenAsync(request.RefreshToken);
        if (userId is null)
            return Result.Failure<AuthResponse>(new Error("Auth.InvalidToken", "Refresh token is invalid or expired."));

        var user = await context.Users
            .Include(u => u.Tenant)
            .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);

        if (user is null || !user.IsActive)
            return Result.Failure<AuthResponse>(new Error("Auth.InvalidToken", "User not found or inactive."));

        await jwtService.RevokeRefreshTokenAsync(request.RefreshToken);

        var newAccessToken = jwtService.GenerateAccessToken(user);
        var newRefreshToken = await jwtService.GenerateRefreshTokenAsync(user.Id);

        return new AuthResponse(
            newAccessToken,
            newRefreshToken,
            3600,
            new UserDto(
                user.Id, user.Email, user.FirstName, user.LastName,
                user.FullName, user.Role.ToString(), user.TenantId,
                user.Tenant?.Name, user.GetPermissions()));
    }
}
