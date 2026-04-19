using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Enums;
using BaashaAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BaashaAI.Infrastructure.Services;

public class CallQueueService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<CallQueueService> logger)
    : BackgroundService, ICallQueueService
{
    private readonly SemaphoreSlim _trigger = new(0, int.MaxValue);
    private readonly int _concurrencyLimit = int.TryParse(
        configuration["Exotel:ConcurrencyLimit"], out var n) ? n : 1;

    // ICallQueueService
    public Task EnqueueCampaignAsync(Guid tenantId, Guid? uploadId, CancellationToken ct = default)
    {
        TriggerProcessing();
        return Task.CompletedTask;
    }

    public void TriggerProcessing()
    {
        _trigger.Release();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("CallQueueService started. ConcurrencyLimit={Limit}", _concurrencyLimit);

        while (!stoppingToken.IsCancellationRequested)
        {
            // Wait for a trigger signal (or timeout every 30s to catch missed triggers)
            await _trigger.WaitAsync(TimeSpan.FromSeconds(30), stoppingToken).ConfigureAwait(false);

            if (stoppingToken.IsCancellationRequested) break;

            await ProcessPendingCallsAsync(stoppingToken);
        }
    }

    private async Task ProcessPendingCallsAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var exotel = scope.ServiceProvider.GetRequiredService<IExotelService>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var webhookBase = config["Exotel:WebhookBaseUrl"]?.TrimEnd('/') ?? "";

        // Count currently active calls (Ringing or InProgress)
        var activeCount = await db.Calls
            .CountAsync(c => c.Status == CallStatus.Ringing || c.Status == CallStatus.InProgress, ct);

        var slots = _concurrencyLimit - activeCount;
        if (slots <= 0) return;

        // Pick next pending calls (oldest first)
        var pending = await db.Calls
            .Where(c => c.Status == CallStatus.Pending)
            .OrderBy(c => c.CreatedAt)
            .Take(slots)
            .ToListAsync(ct);

        if (pending.Count == 0) return;

        logger.LogInformation("Processing {Count} pending calls", pending.Count);

        foreach (var call in pending)
        {
            var callbackUrl = $"{webhookBase}/api/webhook/exotel?tenantId={call.TenantId}";
            var callSid = await exotel.InitiateCallAsync(call.PhoneNumber, callbackUrl, ct);

            if (callSid is not null)
            {
                call.MarkRinging(callSid);
                logger.LogInformation("Call initiated: {CallId} -> SID {Sid}", call.Id, callSid);
            }
            else
            {
                call.MarkFailed("Exotel initiation failed");
                logger.LogWarning("Failed to initiate call: {CallId}", call.Id);
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
