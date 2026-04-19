using BaashaAI.Application.Common.DTOs;

namespace BaashaAI.Application.Common.Interfaces;

public interface ICallStatusNotifier
{
    Task NotifyCallStatusAsync(Guid tenantId, CallDto call, CancellationToken ct = default);
    Task NotifyCampaignStatsAsync(Guid tenantId, CampaignStatsDto stats, CancellationToken ct = default);
}
