namespace BaashaAI.Application.Common.Interfaces;

public interface ICallQueueService
{
    /// <summary>Enqueues all Pending leads for a tenant + optional upload filter.</summary>
    Task EnqueueCampaignAsync(Guid tenantId, Guid? uploadId, CancellationToken ct = default);

    /// <summary>Signals the queue processor to pick up new work.</summary>
    void TriggerProcessing();
}
