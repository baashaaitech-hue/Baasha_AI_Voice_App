using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using BaashaAI.Domain.Entities;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace BaashaAI.Application.Features.Excel.Commands;

public record UploadExcelCommand(
    byte[] FileContent,
    string FileName,
    string Language) : IRequest<Result<Guid>>;

public class UploadExcelCommandHandler(
    IApplicationDbContext context,
    ICurrentUserService currentUser,
    IExcelParseService excelService,
    IParseProgressNotifier progressNotifier,
    IServiceScopeFactory scopeFactory)
    : IRequestHandler<UploadExcelCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(UploadExcelCommand request, CancellationToken cancellationToken)
    {
        var tenantId = currentUser.TenantId;
        var userId = currentUser.UserId;

        if (!tenantId.HasValue || !userId.HasValue)
            return Result.Failure<Guid>(new Error("Upload.NotAllowed", "SuperAdmin cannot upload contacts directly."));

        var (totalRows, contacts, parseErrors) = await excelService.ParseContactsAsync(request.FileContent);

        if (totalRows == 0)
            return Result.Failure<Guid>(new Error("Upload.Empty", "No valid rows found. Ensure columns 'Name' and 'Phone' exist."));

        var upload = ContactUpload.Create(tenantId.Value, userId.Value, request.FileName, totalRows);
        context.ContactUploads.Add(upload);
        await context.SaveChangesAsync(cancellationToken);

        var jobId = upload.Id;

        _ = Task.Run(async () =>
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var ctx = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            try
            {
                var job = await ctx.ContactUploads.FindAsync(jobId);
                if (job is null) return;

                job.Start();
                await ctx.SaveChangesAsync(CancellationToken.None);
                await progressNotifier.SendProgressAsync(jobId.ToString(), 0, totalRows, [], "Processing");

                // Deduplicate: get existing phone numbers for this tenant
                var existingPhones = ctx.Leads
                    .Where(l => l.TenantId == tenantId.Value)
                    .Select(l => l.PhoneNumber)
                    .ToHashSet();

                var processed = 0;
                var failed = 0;
                var errors = new List<string>(parseErrors);
                const int batchSize = 50;

                var uniqueContacts = contacts
                    .Where(c => !existingPhones.Contains(c.Phone))
                    .ToList();

                var duplicateCount = contacts.Count - uniqueContacts.Count;
                if (duplicateCount > 0)
                    errors.Add($"{duplicateCount} duplicate phone number(s) skipped.");

                for (var i = 0; i < uniqueContacts.Count; i += batchSize)
                {
                    var batch = uniqueContacts.Skip(i).Take(batchSize);
                    foreach (var (name, phone) in batch)
                    {
                        ctx.Leads.Add(Lead.Create(tenantId.Value, jobId, name, phone, request.Language));
                        processed++;
                    }

                    await ctx.SaveChangesAsync(CancellationToken.None);
                    job.UpdateProgress(processed, failed);
                    await ctx.SaveChangesAsync(CancellationToken.None);
                    await progressNotifier.SendProgressAsync(jobId.ToString(), processed, totalRows, errors, "Processing");
                }

                job.Complete(processed, failed, errors.Count > 0 ? errors : null);
                await ctx.SaveChangesAsync(CancellationToken.None);
                await progressNotifier.SendProgressAsync(
                    jobId.ToString(), processed, totalRows, errors,
                    errors.Any(e => !e.Contains("skipped")) ? "PartialSuccess" : "Completed");
            }
            catch (Exception ex)
            {
                try
                {
                    var job = await ctx.ContactUploads.FindAsync(jobId);
                    job?.Fail(ex.Message);
                    await ctx.SaveChangesAsync(CancellationToken.None);
                }
                catch { /* swallow nested failure */ }

                await progressNotifier.SendProgressAsync(jobId.ToString(), 0, totalRows, [ex.Message], "Failed");
            }
        }, CancellationToken.None);

        return Result.Success(jobId);
    }
}
