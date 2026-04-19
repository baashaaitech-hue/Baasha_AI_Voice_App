using System.Net.Http.Headers;
using System.Text;
using BaashaAI.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BaashaAI.Infrastructure.Services;

public class ExotelService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<ExotelService> logger) : IExotelService
{
    private ExotelOptions GetOptions()
    {
        var sec = configuration.GetSection("Exotel");
        return new ExotelOptions
        {
            AccountSid = sec["AccountSid"] ?? throw new InvalidOperationException("Exotel AccountSid missing"),
            ApiKey = sec["ApiKey"] ?? throw new InvalidOperationException("Exotel ApiKey missing"),
            ApiKeyPwd = sec["ApiKeyPwd"] ?? throw new InvalidOperationException("Exotel ApiKeyPwd missing"),
            ExoPhone = sec["ExoPhone"] ?? throw new InvalidOperationException("Exotel ExoPhone missing"),
            WebhookBaseUrl = sec["WebhookBaseUrl"] ?? throw new InvalidOperationException("Exotel WebhookBaseUrl missing"),
            Subdomain = sec["Subdomain"] ?? "api.exotel.com"
        };
    }

    public async Task<string?> InitiateCallAsync(string toNumber, string callbackUrl, CancellationToken ct = default)
    {
        var opt = GetOptions();
        var client = httpClientFactory.CreateClient("Exotel");

        // Basic auth: ApiKey:ApiKeyPwd
        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{opt.ApiKey}:{opt.ApiKeyPwd}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        var url = $"https://{opt.Subdomain}/v1/Accounts/{opt.AccountSid}/Calls/connect.json";

        var formData = new FormUrlEncodedContent([
            new("From", opt.ExoPhone),
            new("To", FormatPhone(toNumber)),
            new("CallerId", opt.ExoPhone),
            new("StatusCallback", callbackUrl),
            new("StatusCallbackEvents[]", "terminal"),
            new("Record", "false"),
            new("TimeLimit", "300"),     // 5 min max
            new("TimeOut", "30")         // ring timeout
        ]);

        try
        {
            var response = await client.PostAsync(url, formData, ct);
            var body = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError("Exotel call failed. Status: {Status}, Body: {Body}", response.StatusCode, body);
                return null;
            }

            // Parse Sid from XML response: <Sid>xxxxx</Sid>
            var sid = ExtractXmlValue(body, "Sid");
            logger.LogInformation("Exotel call initiated. CallSid: {Sid}, To: {To}", sid, toNumber);
            return sid;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception initiating Exotel call to {To}", toNumber);
            return null;
        }
    }

    public async Task<string?> GetCallStatusAsync(string callSid, CancellationToken ct = default)
    {
        var opt = GetOptions();
        var client = httpClientFactory.CreateClient("Exotel");

        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{opt.ApiKey}:{opt.ApiKeyPwd}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        var url = $"https://{opt.Subdomain}/v1/Accounts/{opt.AccountSid}/Calls/{callSid}.json";

        try
        {
            var response = await client.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode) return null;
            var body = await response.Content.ReadAsStringAsync(ct);
            return ExtractXmlValue(body, "Status");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception fetching status for CallSid {Sid}", callSid);
            return null;
        }
    }

    private static string FormatPhone(string number)
    {
        // Ensure E.164 format for India (+91)
        var digits = new string(number.Where(char.IsDigit).ToArray());
        if (digits.Length == 10) return $"+91{digits}";
        if (digits.Length == 12 && digits.StartsWith("91")) return $"+{digits}";
        return $"+{digits}";
    }

    private static string? ExtractXmlValue(string xml, string tag)
    {
        var open = $"<{tag}>";
        var close = $"</{tag}>";
        var start = xml.IndexOf(open, StringComparison.OrdinalIgnoreCase);
        if (start < 0) return null;
        start += open.Length;
        var end = xml.IndexOf(close, start, StringComparison.OrdinalIgnoreCase);
        return end < 0 ? null : xml[start..end].Trim();
    }

    private record ExotelOptions
    {
        public string AccountSid { get; init; } = "";
        public string ApiKey { get; init; } = "";
        public string ApiKeyPwd { get; init; } = "";
        public string ExoPhone { get; init; } = "";
        public string WebhookBaseUrl { get; init; } = "";
        public string Subdomain { get; init; } = "";
    }
}
