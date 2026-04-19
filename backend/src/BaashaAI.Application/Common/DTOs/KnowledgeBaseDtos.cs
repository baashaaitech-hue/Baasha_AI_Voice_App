namespace BaashaAI.Application.Common.DTOs;

public record KnowledgeDocumentDto(
    Guid Id,
    string FileName,
    string FileType,
    long FileSizeBytes,
    string Status,
    int ChunkCount,
    string? ErrorMessage,
    DateTime CreatedAt);
