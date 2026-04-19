using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;

namespace BaashaAI.Application.Features.Auth.Commands;

public record LogoutCommand(string RefreshToken) : IRequest<Result>;

public class LogoutCommandHandler(IJwtService jwtService) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await jwtService.RevokeRefreshTokenAsync(request.RefreshToken);
        return Result.Success();
    }
}
