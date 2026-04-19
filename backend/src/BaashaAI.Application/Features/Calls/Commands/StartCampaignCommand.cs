using BaashaAI.Application.Common.DTOs;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using BaashaAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Features.Calls.Commands;

public record StartCampaignCommand(Guid TenantId, Guid? UploadId) : IRequest<Result<StartCampaignResponse>>;

public class StartCampaignCommandHandler(
    IApplicationDbContext context,
    ICallQueueService callQueue) : IRequestHandler<StartCampaignCommand, Result<StartCampaignResponse>>
{
    public async Task<Result<StartCampaignResponse>> Handle(StartCampaignCommand request, CancellationToken cancellationToken)
    {
        // Check tenant plan allows calls (basic check)
        var tenant = await context.Tenants
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken);

        if (tenant is null)
            return Result.Failure<StartCampaignResponse>(Error.NotFound);

        if (!tenant.IsActive)
            return Result.Failure<StartCampaignResponse>(Error.Forbidden);

        // Get leads that need to be called (Queued or retryable Failed)
        var leadsQuery = context.Leads
            .Where(l => l.TenantId == request.TenantId
                     && (l.Status == LeadStatus.Queued || l.Status == LeadStatus.Failed));

        if (request.UploadId.HasValue)
            leadsQuery = leadsQuery.Where(l => l.ContactUploadId == request.UploadId.Value);

        var leads = await leadsQuery.ToListAsync(cancellationToken);

        if (leads.Count == 0)
            return Result<StartCampaignResponse>.Success(new StartCampaignResponse(0, "No leads available to call."));

        // Create Call records for each lead (only if no active/pending call exists)
        var existingActiveCallLeadIds = await context.Calls
            .Where(c => c.TenantId == request.TenantId
                     && (c.Status == CallStatus.Pending || c.Status == CallStatus.Ringing || c.Status == CallStatus.InProgress))
            .Select(c => c.LeadId)
            .ToListAsync(cancellationToken);

        var newCalls = leads
            .Where(l => !existingActiveCallLeadIds.Contains(l.Id))
            .Select(l => Call.Create(l.TenantId, l.Id, l.PhoneNumber, l.Language))
            .ToList();

        context.Calls.AddRange(newCalls);
        await context.SaveChangesAsync(cancellationToken);

        // Signal background service to start processing
        callQueue.TriggerProcessing();

        return Result<StartCampaignResponse>.Success(
            new StartCampaignResponse(newCalls.Count, $"Campaign started. {newCalls.Count} calls queued."));
    }
}
