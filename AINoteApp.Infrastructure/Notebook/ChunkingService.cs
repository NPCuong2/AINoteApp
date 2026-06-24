using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;

namespace AINoteApp.Infrastructure.Notebook;

public class ChunkingService : IChunkingService
{
    private const int MaxChunkLength = 1400;
    private const int OverlapLength = 160;

    public IReadOnlyList<SourceChunk> Chunk(Guid sourceId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return [];

        var chunks = new List<SourceChunk>();
        var index = 0;
        var position = 0;
        while (position < content.Length)
        {
            var length = Math.Min(MaxChunkLength, content.Length - position);
            var text = content.Substring(position, length).Trim();
            if (!string.IsNullOrWhiteSpace(text))
            {
                chunks.Add(new SourceChunk
                {
                    SourceId = sourceId,
                    Index = index++,
                    Content = text,
                    Locator = $"chunk {index}",
                    TokenEstimate = Math.Max(1, text.Length / 4)
                });
            }

            if (position + length >= content.Length)
                break;

            position += Math.Max(1, MaxChunkLength - OverlapLength);
        }

        return chunks;
    }
}
