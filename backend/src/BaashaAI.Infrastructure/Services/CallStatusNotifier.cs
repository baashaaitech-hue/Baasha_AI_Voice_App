using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace BaashaAI.Infrastructure.Services;

public class CallStatusNotifier(IHubContext<CallStatusHub> hub) : ICallStatusNotifier
{
    public async Task NotifyCallStatusAsync(Guid tenantId, CallDto call, CancellationToken ct = default)
    {
        await hub.Clients.Group($"tenant-{tenantId}")
            .SendAsync("CallStatusUpdated", call, ct);
    }

    public async Task NotifyCampaignStatsAsync(Guid tenantId, CampaignStatsDto stats, CancellationToken ct = default)
    {
        await hub.Clients.Group($"tenant-{tenantId}")
            .SendAsync("CampaignStatsUpdated", stats, ct);
    }
}
