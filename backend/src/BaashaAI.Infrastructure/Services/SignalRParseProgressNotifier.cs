using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace BaashaAI.Infrastructure.Services;

public class SignalRParseProgressNotifier(IHubContext<ParseProgressHub> hubContext) : IParseProgressNotifier
{
    public async Task SendProgressAsync(string jobId, int processed, int total, List<string> errors, string status)
    {
        var percent = total > 0 ? (int)((double)processed / total * 100) : 0;

        await hubContext.Clients.Group($"job-{jobId}").SendAsync("ParseProgress", new
        {
            jobId,
            percent,
            processed,
            total,
            errors,
            status
        });
    }
}
