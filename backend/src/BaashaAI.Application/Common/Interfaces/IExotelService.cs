namespace BaashaAI.Application.Common.Interfaces;

public interface IExotelService
{
    /// <summary>Initiates an outbound call. Returns the Exotel CallSid on success.</summary>
    Task<string?> InitiateCallAsync(string toNumber, string callbackUrl, CancellationToken ct = default);

    /// <summary>Fetches live call status from Exotel (for polling if webhook missed).</summary>
    Task<string?> GetCallStatusAsync(string callSid, CancellationToken ct = default);
}
