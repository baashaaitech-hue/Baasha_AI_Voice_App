using BaashaAI.Domain.Common;

namespace BaashaAI.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string ContactEmail { get; private set; } = string.Empty;
    public string ContactPhone { get; private set; } = string.Empty;
    public string? LogoUrl { get; private set; }
    public Guid PlanId { get; private set; }
    public PricingPlan Plan { get; private set; } = null!;
    public string DefaultLanguage { get; private set; } = "en";
    public string SupportedLanguagesJson { get; private set; } = "[\"en\"]";
    public int ConcurrencyLimit { get; private set; } = 3;
    public bool IsActive { get; private set; } = true;
    public DateTime? TrialEndsAt { get; private set; }
    public ICollection<User> Users { get; private set; } = [];

    private Tenant() { }

    public static Tenant Create(
        string name,
        string contactEmail,
        string contactPhone,
        Guid planId,
        string defaultLanguage,
        List<string> supportedLanguages,
        int concurrencyLimit,
        DateTime? trialEndsAt = null)
    {
        return new Tenant
        {
            Name = name,
            Slug = GenerateSlug(name),
            ContactEmail = contactEmail,
            ContactPhone = contactPhone,
            PlanId = planId,
            DefaultLanguage = defaultLanguage,
            SupportedLanguagesJson = System.Text.Json.JsonSerializer.Serialize(supportedLanguages),
            ConcurrencyLimit = concurrencyLimit,
            TrialEndsAt = trialEndsAt,
            IsActive = true
        };
    }

    public void Update(string name, string contactEmail, string contactPhone,
        Guid planId, string defaultLanguage, List<string> supportedLanguages,
        int concurrencyLimit, string? logoUrl)
    {
        Name = name;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        PlanId = planId;
        DefaultLanguage = defaultLanguage;
        SupportedLanguagesJson = System.Text.Json.JsonSerializer.Serialize(supportedLanguages);
        ConcurrencyLimit = concurrencyLimit;
        LogoUrl = logoUrl;
        MarkUpdated();
    }

    public void SetActive(bool isActive) { IsActive = isActive; MarkUpdated(); }

    public List<string> GetSupportedLanguages() =>
        System.Text.Json.JsonSerializer.Deserialize<List<string>>(SupportedLanguagesJson) ?? ["en"];

    private static string GenerateSlug(string name) =>
        System.Text.RegularExpressions.Regex
            .Replace(name.ToLowerInvariant().Trim(), @"[^a-z0-9]+", "-")
            .Trim('-');
}
