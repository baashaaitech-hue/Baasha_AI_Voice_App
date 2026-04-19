using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Infrastructure.Redis;
using StackExchange.Redis;
using System.Text;
using System.Text.Json;

namespace BaashaAI.Infrastructure.Services;

public class KnowledgeStoreService(IRedisConnectionFactory redis) : IKnowledgeStoreService
{
    private const int ChunkSize = 500;

    public async Task<int> IndexDocumentAsync(Guid tenantId, Guid documentId, string text, CancellationToken ct = default)
    {
        var db = redis.GetDatabase();
        var chunks = ChunkText(text, ChunkSize);

        // Delete existing chunks for this document first (idempotent)
        await DeleteDocumentAsync(tenantId, documentId, ct);

        // Store each chunk as a Redis hash
        var batch = db.CreateBatch();
        var tasks = new List<Task>();
        for (var i = 0; i < chunks.Count; i++)
        {
            var key = $"kb:{tenantId}:{documentId}:{i}";
            tasks.Add(batch.HashSetAsync(key, new HashEntry[]
            {
                new("text", chunks[i]),
                new("docId", documentId.ToString()),
                new("tenantId", tenantId.ToString()),
                new("chunkIndex", i)
            }));
        }
        batch.Execute();
        await Task.WhenAll(tasks);

        // Store an index key listing all chunk indices for this document
        var indexKey = $"kb-index:{tenantId}:{documentId}";
        await db.StringSetAsync(indexKey, chunks.Count.ToString());

        return chunks.Count;
    }

    public async Task<List<string>> RetrieveChunksAsync(Guid tenantId, string query, int topK = 5, CancellationToken ct = default)
    {
        var db = redis.GetDatabase();
        var results = new List<string>();

        // Scan for all KB keys for this tenant and do keyword matching (MVP approach)
        var server = redis.GetServer();
        var pattern = $"kb:{tenantId}:*:*";

        await foreach (var key in server.KeysAsync(pattern: pattern))
        {
            var text = await db.HashGetAsync(key.ToString(), "text");
            if (text.HasValue && ContainsKeywords(text!, query))
                results.Add(text!);

            if (results.Count >= topK * 3) break; // Over-fetch then trim
        }

        // Return top-K most relevant (keyword overlap scoring)
        var queryWords = query.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return results
            .OrderByDescending(r => queryWords.Count(w => r.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .Take(topK)
            .ToList();
    }

    public async Task DeleteDocumentAsync(Guid tenantId, Guid documentId, CancellationToken ct = default)
    {
        var db = redis.GetDatabase();
        var server = redis.GetServer();
        var pattern = $"kb:{tenantId}:{documentId}:*";

        var keysToDelete = new List<RedisKey>();
        await foreach (var key in server.KeysAsync(pattern: pattern))
            keysToDelete.Add(key);

        keysToDelete.Add($"kb-index:{tenantId}:{documentId}");

        if (keysToDelete.Count > 0)
            await db.KeyDeleteAsync(keysToDelete.ToArray());
    }

    private static bool ContainsKeywords(string text, string query)
    {
        var words = query.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lower = text.ToLowerInvariant();
        return words.Any(w => lower.Contains(w));
    }

    private static List<string> ChunkText(string text, int chunkSize)
    {
        var chunks = new List<string>();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var current = new StringBuilder();

        foreach (var word in words)
        {
            if (current.Length + word.Length + 1 > chunkSize && current.Length > 0)
            {
                chunks.Add(current.ToString().Trim());
                current.Clear();
            }
            current.Append(word).Append(' ');
        }

        if (current.Length > 0)
            chunks.Add(current.ToString().Trim());

        return chunks;
    }
}
