using BaashaAI.Application.Common.Interfaces;
using System.Text;

namespace BaashaAI.Infrastructure.Services;

public class DocumentTextExtractor : IDocumentTextExtractor
{
    private static readonly HashSet<string> SupportedTypes = new(StringComparer.OrdinalIgnoreCase)
        { "txt", "text", "pdf", "docx" };

    public bool IsSupported(string fileType) =>
        SupportedTypes.Contains(fileType.TrimStart('.').ToLowerInvariant());

    public Task<string> ExtractTextAsync(byte[] content, string fileType, CancellationToken ct = default)
    {
        var ext = fileType.TrimStart('.').ToLowerInvariant();
        return ext switch
        {
            "txt" or "text" => Task.FromResult(Encoding.UTF8.GetString(content)),
            "pdf" => ExtractFromPdfAsync(content),
            "docx" => ExtractFromDocxAsync(content),
            _ => throw new NotSupportedException($"File type '{fileType}' is not supported.")
        };
    }

    private static Task<string> ExtractFromPdfAsync(byte[] content)
    {
        // PdfPig extraction — package: UglyToad.PdfPig
        // Requires: <PackageReference Include="UglyToad.PdfPig" Version="0.1.9" />
        try
        {
            using var pdf = UglyToad.PdfPig.PdfDocument.Open(content);
            var sb = new StringBuilder();
            foreach (var page in pdf.GetPages())
                sb.AppendLine(string.Join(" ", page.GetWords().Select(w => w.Text)));
            return Task.FromResult(sb.ToString());
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to extract text from PDF: {ex.Message}", ex);
        }
    }

    private static Task<string> ExtractFromDocxAsync(byte[] content)
    {
        // DocumentFormat.OpenXml extraction
        // Requires: <PackageReference Include="DocumentFormat.OpenXml" Version="3.1.0" />
        try
        {
            using var ms = new MemoryStream(content);
            using var wordDoc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(ms, false);
            var body = wordDoc.MainDocumentPart?.Document?.Body;
            if (body is null) return Task.FromResult(string.Empty);

            var sb = new StringBuilder();
            foreach (var para in body.Descendants<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
                sb.AppendLine(para.InnerText);

            return Task.FromResult(sb.ToString());
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to extract text from DOCX: {ex.Message}", ex);
        }
    }
}
