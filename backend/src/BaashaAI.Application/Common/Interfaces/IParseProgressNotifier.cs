namespace BaashaAI.Application.Common.Interfaces;

public interface IParseProgressNotifier
{
    Task SendProgressAsync(string jobId, int processed, int total, List<string> errors, string status);
}
