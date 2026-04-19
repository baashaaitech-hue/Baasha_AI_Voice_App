namespace BaashaAI.Application.Common.Interfaces;

public interface IDocumentTextExtractor
{
    Task<string> ExtractTextAsync(byte[] content, string fileType, CancellationToken ct = default);
    bool IsSupported(string fileType);
}
