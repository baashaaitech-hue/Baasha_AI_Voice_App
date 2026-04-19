using BaashaAI.Domain.Common;

namespace BaashaAI.Domain.Entities;

public class CallScript : BaseEntity
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string IntroText { get; private set; } = string.Empty;
    public string FaqJson { get; private set; } = "[]";
    public string EscalationPhrasesJson { get; private set; } = "[]";
    public bool IsActive { get; private set; } = true;
    public int Version { get; private set; } = 1;

    private CallScript() { }

    public static CallScript Create(
        Guid tenantId,
        string name,
        string introText,
        List<FaqEntry> faqs,
        List<string> escalationPhrases,
        int version = 1)
    {
        return new CallScript
        {
            TenantId = tenantId,
            Name = name,
            IntroText = introText,
            FaqJson = System.Text.Json.JsonSerializer.Serialize(faqs),
            EscalationPhrasesJson = System.Text.Json.JsonSerializer.Serialize(escalationPhrases),
            Version = version,
            IsActive = true
        };
    }

    public void Update(string name, string introText, List<FaqEntry> faqs, List<string> escalationPhrases)
    {
        Name = name;
        IntroText = introText;
        FaqJson = System.Text.Json.JsonSerializer.Serialize(faqs);
        EscalationPhrasesJson = System.Text.Json.JsonSerializer.Serialize(escalationPhrases);
        MarkUpdated();
    }

    public void SetActive(bool isActive) { IsActive = isActive; MarkUpdated(); }

    public List<FaqEntry> GetFaqs() =>
        System.Text.Json.JsonSerializer.Deserialize<List<FaqEntry>>(FaqJson) ?? [];

    public List<string> GetEscalationPhrases() =>
        System.Text.Json.JsonSerializer.Deserialize<List<string>>(EscalationPhrasesJson) ?? [];
}

public record FaqEntry(string Question, string Answer);
