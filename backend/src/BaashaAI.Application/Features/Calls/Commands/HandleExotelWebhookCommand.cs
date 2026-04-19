using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BaashaAI.Application.Features.Calls.Commands;

public record HandleExotelWebhookCommand(
    string CallSid,
    string Status,           // "in-progress", "completed", "failed", "no-answer", "busy", "ringing"
    string? Duration
) : IRequest<Result<bool>>;

public class HandleExotelWebhookCommandHandler(
    IApplicationDbContext context,
    ICallStatusNotifier notifier,
    ICallQueueService callQueue,
    ILogger<HandleExotelWebhookCommandHandler> logger)
    : IRequestHandler<HandleExotelWebhookCommand, Result<bool>>
{
    private const int MaxRetries = 2;

    public async Task<Result<bool>> Handle(HandleExotelWebhookCommand request, CancellationToken cancellationToken)
    {
        var call = await context.Calls
            .Include(c => c.Lead)
            .FirstOrDefaultAsync(c => c.ExotelCallSid == request.CallSid, cancellationToken);

        if (call is null)
        {
            logger.LogWarning("Webhook received for unknown CallSid: {CallSid}", request.CallSid);
            return Result<bool>.Success(true); // ack to Exotel even if we don't know the call
        }

        var prevStatus = call.Status;

        switch (request.Status.ToLowerInvariant())
        {
            case "ringing":
                if (call.Status == CallStatus.Pending) call.MarkRinging(request.CallSid);
                break;

            case "in-progress":
                call.MarkInProgress();
                break;

            case "completed":
                int.TryParse(request.Duration, out var dur);
                call.MarkCompleted(dur > 0 ? dur : null);
                call.Lead.UpdateStatus(LeadStatus.Completed);
                break;

            case "failed":
                if (call.RetryCount < MaxRetries)
                {
                    call.IncrementRetry();
                    callQueue.TriggerProcessing();
                }
                else
                {
                    call.MarkFailed("Exotel reported failed");
                    call.Lead.UpdateStatus(LeadStatus.Failed);
                }
                break;

            case "no-answer":
                if (call.RetryCount < MaxRetries)
                {
                    call.IncrementRetry();
                    callQueue.TriggerProcessing();
                }
                else
                {
                    call.MarkNoAnswer();
                    call.Lead.UpdateStatus(LeadStatus.Failed);
                }
                break;

            case "busy":
                if (call.RetryCount < MaxRetries)
                {
                    call.IncrementRetry();
                    callQueue.TriggerProcessing();
                }
                else
                {
                    call.MarkBusy();
                    call.Lead.UpdateStatus(LeadStatus.Failed);
                }
                break;

            default:
                logger.LogWarning("Unknown Exotel status: {Status} for CallSid: {CallSid}", request.Status, request.CallSid);
                break;
        }

        await context.SaveChangesAsync(cancellationToken);

        // Broadcast to frontend via SignalR
        var dto = new CallDto(
            call.Id, call.LeadId, call.Lead.Name, call.PhoneNumber,
            call.Language, call.Status.ToString(), call.ExotelCallSid,
            call.StartedAt, call.EndedAt, call.DurationSeconds,
            call.RetryCount, call.FailureReason, call.CreatedAt);

        await notifier.NotifyCallStatusAsync(call.TenantId, dto, cancellationToken);

        return Result<bool>.Success(true);
    }
}
