using BaashaAI.Domain.Common;

namespace BaashaAI.Domain.Entities;

public class PricingPlan : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal PricePerMonth { get; private set; }
    public int MaxConcurrentCalls { get; private set; }
    public int MaxLeadsPerMonth { get; private set; }   // -1 = unlimited
    public int MaxUsers { get; private set; }            // -1 = unlimited
    public string FeaturesJson { get; private set; } = "[]";
    public bool IsActive { get; private set; } = true;
    public int SortOrder { get; private set; }
    public bool IncludesRAG { get; private set; } = false;
    public int MaxKBDocuments { get; private set; } = 0;
    public int MaxScriptVersions { get; private set; } = 1;

    private PricingPlan() { }

    public static PricingPlan Create(
        string name,
        string description,
        decimal pricePerMonth,
        int maxConcurrentCalls,
        int maxLeadsPerMonth,
        int maxUsers,
        List<string> features,
        int sortOrder = 0,
        bool includesRAG = false,
        int maxKBDocuments = 0,
        int maxScriptVersions = 1)
    {
        return new PricingPlan
        {
            Name = name,
            Description = description,
            PricePerMonth = pricePerMonth,
            MaxConcurrentCalls = maxConcurrentCalls,
            MaxLeadsPerMonth = maxLeadsPerMonth,
            MaxUsers = maxUsers,
            FeaturesJson = System.Text.Json.JsonSerializer.Serialize(features),
            SortOrder = sortOrder,
            IsActive = true,
            IncludesRAG = includesRAG,
            MaxKBDocuments = maxKBDocuments,
            MaxScriptVersions = maxScriptVersions
        };
    }

    public void Update(string name, string description, decimal pricePerMonth,
        int maxConcurrentCalls, int maxLeadsPerMonth, int maxUsers, List<string> features,
        bool includesRAG = false, int maxKBDocuments = 0, int maxScriptVersions = 1)
    {
        Name = name;
        Description = description;
        PricePerMonth = pricePerMonth;
        MaxConcurrentCalls = maxConcurrentCalls;
        MaxLeadsPerMonth = maxLeadsPerMonth;
        MaxUsers = maxUsers;
        FeaturesJson = System.Text.Json.JsonSerializer.Serialize(features);
        IncludesRAG = includesRAG;
        MaxKBDocuments = maxKBDocuments;
        MaxScriptVersions = maxScriptVersions;
        MarkUpdated();
    }

    public void SetActive(bool isActive) { IsActive = isActive; MarkUpdated(); }

    public List<string> GetFeatures() =>
        System.Text.Json.JsonSerializer.Deserialize<List<string>>(FeaturesJson) ?? [];
}
