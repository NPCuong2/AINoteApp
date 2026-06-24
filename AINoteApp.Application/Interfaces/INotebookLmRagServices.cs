using AINoteApp.Application.DTOs;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;

namespace AINoteApp.Application.Interfaces;

public interface IDocumentIngestionService
{
    Task<string> ExtractTextAsync(Stream stream, string fileName, string? contentType, SourceType type, CancellationToken ct = default);
    Task<string> ExtractUrlAsync(string url, CancellationToken ct = default);
    Task<string> ExtractYouTubeTranscriptAsync(string transcriptOrUrl, CancellationToken ct = default);
}

public interface IChunkingService
{
    IReadOnlyList<SourceChunk> Chunk(Guid sourceId, string content);
}

public interface IEmbeddingService
{
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
    string Model { get; }
}

public interface IRagSearchService
{
    Task<IReadOnlyList<SearchResultDto>> SearchAsync(Guid notebookId, string query, string mode, int limit, CancellationToken ct = default);
}
