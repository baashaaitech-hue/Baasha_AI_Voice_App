using BaashaAI.Application.Features.Leads.Queries;

namespace BaashaAI.Application.Common.Interfaces;

public interface IExcelExportService
{
    Task<byte[]> ExportLeadsAsync(List<ExportRow> rows);
    Task<byte[]> GenerateContactTemplateAsync();
}
