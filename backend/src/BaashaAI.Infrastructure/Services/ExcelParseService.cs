using System.Text.RegularExpressions;
using BaashaAI.Application.Common.Interfaces;
using OfficeOpenXml;

namespace BaashaAI.Infrastructure.Services;

public partial class ExcelParseService : IExcelParseService
{
    private static readonly Regex IndianMobileRegex = IndianMobile();

    public Task<(int TotalRows, List<(string Name, string Phone)> Contacts, List<string> Errors)>
        ParseContactsAsync(byte[] fileContent)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var stream = new MemoryStream(fileContent);
        using var package = new ExcelPackage(stream);

        var worksheet = package.Workbook.Worksheets.FirstOrDefault();
        if (worksheet is null)
            return Task.FromResult((0, new List<(string, string)>(), new List<string> { "No worksheet found in file." }));

        // Locate header row — find Name and Phone columns (case-insensitive)
        int nameCol = -1, phoneCol = -1;
        for (var col = 1; col <= worksheet.Dimension?.Columns; col++)
        {
            var header = worksheet.Cells[1, col].Text.Trim().ToLowerInvariant();
            if (header is "name" or "contact name" or "full name") nameCol = col;
            if (header is "phone" or "phone number" or "mobile" or "mobile number") phoneCol = col;
        }

        if (nameCol == -1 || phoneCol == -1)
        {
            var missing = new List<string>();
            if (nameCol == -1) missing.Add("'Name'");
            if (phoneCol == -1) missing.Add("'Phone'");
            return Task.FromResult((0, new List<(string, string)>(),
                new List<string> { $"Required column(s) missing: {string.Join(", ", missing)}." }));
        }

        var contacts = new List<(string Name, string Phone)>();
        var errors = new List<string>();
        var totalDataRows = (worksheet.Dimension?.Rows ?? 1) - 1;

        for (var row = 2; row <= worksheet.Dimension!.Rows; row++)
        {
            var name = worksheet.Cells[row, nameCol].Text.Trim();
            var rawPhone = worksheet.Cells[row, phoneCol].Text.Trim();

            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(rawPhone)) continue;

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add($"Row {row}: Name is empty.");
                continue;
            }

            var normalised = NormaliseIndianPhone(rawPhone);
            if (normalised is null)
            {
                errors.Add($"Row {row}: '{rawPhone}' is not a valid Indian mobile number.");
                continue;
            }

            contacts.Add((name, normalised));
        }

        return Task.FromResult((totalDataRows, contacts, errors));
    }

    private static string? NormaliseIndianPhone(string raw)
    {
        var digits = Regex.Replace(raw, @"\D", "");

        // Strip country code prefix
        if (digits.StartsWith("0091")) digits = digits[4..];
        else if (digits.StartsWith("91") && digits.Length == 12) digits = digits[2..];

        if (digits.Length != 10) return null;
        if (!IndianMobileRegex.IsMatch(digits)) return null;

        return $"+91{digits}";
    }

    [GeneratedRegex(@"^[6-9]\d{9}$")]
    private static partial Regex IndianMobile();
}
