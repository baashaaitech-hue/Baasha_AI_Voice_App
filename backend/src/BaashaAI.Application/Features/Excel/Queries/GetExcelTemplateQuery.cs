using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Common;
using MediatR;

namespace BaashaAI.Application.Features.Excel.Queries;

public record GetExcelTemplateQuery : IRequest<Result<byte[]>>;

public class GetExcelTemplateQueryHandler(IExcelExportService excelExportService)
    : IRequestHandler<GetExcelTemplateQuery, Result<byte[]>>
{
    public async Task<Result<byte[]>> Handle(GetExcelTemplateQuery request, CancellationToken cancellationToken)
    {
        var bytes = await excelExportService.GenerateContactTemplateAsync();
        return bytes;
    }
}
