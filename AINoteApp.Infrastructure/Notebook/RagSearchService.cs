using System.Text.Json;
using System.Text.RegularExpressions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Notebook;

public class RagSearchService : IRagSearchService
{
    private readonly AppDbContext _db;
    private readonly IEmbeddingService _embeddingService;

    public RagSearchService(AppDbContext db, IEmbeddingService embeddingService)
    {
        _db = db;
        _embeddingService = embeddingService;
    }

    public async Task<IReadOnlyList<SearchResultDto>> SearchAsync(Guid notebookId, string query, string mode, int limit, CancellationToken ct = default)
    {
        limit = Math.Clamp(limit, 1, 20);
        var queryVector = await _embeddingService.EmbedAsync(query, ct);
        var terms = Regex.Matches(query.ToLowerInvariant(), "[\\p{L}\\p{N}]+").Select(x => x.Value).Where(x => x.Length > 2).Distinct().ToList();
        var chunks = await _db.SourceChunks
            .Include(c => c.Source)
            .Include(c => c.Embedding)
            .Where(c => c.Source.NotebookId == notebookId)
            .ToListAsync(ct);

        var normalizedMode = string.IsNullOrWhiteSpace(mode) ? "hybrid" : mode.ToLowerInvariant();
        var results = chunks.Select(chunk =>
        {
            var lexical = terms.Count == 0 ? 0 : terms.Count(term => chunk.Content.Contains(term, StringComparison.OrdinalIgnoreCase)) / (double)terms.Count;
            var semantic = chunk.Embedding is null ? 0 : Cosine(queryVector, JsonSerializer.Deserialize<float[]>(chunk.Embedding.VectorJson) ?? []);
            var score = normalizedMode switch
            {
                "semantic" => semantic,
                "keyword" => lexical,
                _ => semantic * 0.7 + lexical * 0.3
            };
            return new SearchResultDto(chunk.SourceId, chunk.Id, chunk.Source.Title, chunk.Locator, Trim(chunk.Content, 420), score);
        });

        return results.OrderByDescending(x => x.Score).ThenBy(x => x.SourceTitle).Take(limit).ToList();
    }

    private static double Cosine(IReadOnlyList<float> left, IReadOnlyList<float> right)
    {
        if (left.Count == 0 || right.Count == 0)
            return 0;

        var length = Math.Min(left.Count, right.Count);
        double dot = 0;
        double leftNorm = 0;
        double rightNorm = 0;
        for (var i = 0; i < length; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }

        return leftNorm == 0 || rightNorm == 0 ? 0 : dot / (Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
    }

    private static string Trim(string value, int length) => value.Length <= length ? value : value[..length] + "...";
}
