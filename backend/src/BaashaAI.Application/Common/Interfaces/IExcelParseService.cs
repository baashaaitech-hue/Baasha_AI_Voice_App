namespace BaashaAI.Application.Common.Interfaces;

public interface IExcelParseService
{
    Task<(int TotalRows, List<(string Name, string Phone)> Contacts, List<string> Errors)>
        ParseContactsAsync(byte[] fileContent);
}
