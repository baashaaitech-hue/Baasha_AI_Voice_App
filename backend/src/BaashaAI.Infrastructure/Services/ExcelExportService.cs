using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Application.Features.Leads.Queries;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace BaashaAI.Infrastructure.Services;

public class ExcelExportService : IExcelExportService
{
    public Task<byte[]> ExportLeadsAsync(List<ExportRow> rows)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Leads");

        // Headers
        string[] headers = ["Name", "Phone", "Status", "Language", "Lead Score", "Transcript", "Called At", "Uploaded At", "Source File"];
        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cells[1, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(108, 99, 255));
            cell.Style.Font.Color.SetColor(Color.White);
        }

        // Rows
        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var excelRow = r + 2;
            ws.Cells[excelRow, 1].Value = row.Name;
            ws.Cells[excelRow, 2].Value = row.PhoneNumber;
            ws.Cells[excelRow, 3].Value = row.Status;
            ws.Cells[excelRow, 4].Value = row.Language;
            ws.Cells[excelRow, 5].Value = row.LeadScore;
            ws.Cells[excelRow, 6].Value = row.TranscriptSnippet;
            ws.Cells[excelRow, 7].Value = row.CalledAt;
            ws.Cells[excelRow, 8].Value = row.CreatedAt;
            ws.Cells[excelRow, 9].Value = row.UploadFileName;

            if (r % 2 == 1)
            {
                using var range = ws.Cells[excelRow, 1, excelRow, 9];
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(240, 242, 245));
            }
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        return Task.FromResult(package.GetAsByteArray());
    }

    public Task<byte[]> GenerateContactTemplateAsync()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Contacts");

        string[] headers = ["Name", "Phone"];
        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cells[1, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(108, 99, 255));
            cell.Style.Font.Color.SetColor(Color.White);
        }

        ws.Cells[2, 1].Value = "John Doe";
        ws.Cells[2, 2].Value = "+919876543210";

        using var sampleRange = ws.Cells[2, 1, 2, 2];
        sampleRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
        sampleRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(240, 242, 245));

        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        return Task.FromResult(package.GetAsByteArray());
    }
}
