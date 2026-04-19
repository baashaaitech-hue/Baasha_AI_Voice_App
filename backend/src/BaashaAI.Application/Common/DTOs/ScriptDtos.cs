namespace BaashaAI.Application.Common.DTOs;

public record ScriptDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string IntroText,
    List<FaqEntryDto> Faqs,
    List<string> EscalationPhrases,
    bool IsActive,
    int Version,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record FaqEntryDto(string Question, string Answer);

public record CreateScriptRequest(
    string Name,
    string IntroText,
    List<FaqEntryDto> Faqs,
    List<string> EscalationPhrases);

public record UpdateScriptRequest(
    string Name,
    string IntroText,
    List<FaqEntryDto> Faqs,
    List<string> EscalationPhrases);
