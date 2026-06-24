using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AINoteApp.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AINoteApp.Infrastructure.Notebook;

public class GeminiEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;
    public string Model => "text-embedding-004";

    public GeminiEmbeddingService(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _configuration = configuration;
    }

    public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        var apiKey = _configuration["GoogleAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return BuildLocalEmbedding(text);

        var body = new
        {
            model = $"models/{Model}",
            content = new { parts = new[] { new { text } } },
            taskType = "RETRIEVAL_DOCUMENT"
        };

        var response = await _http.PostAsJsonAsync($"https://generativelanguage.googleapis.com/v1beta/models/{Model}:embedContent?key={apiKey}", body, ct);
        if (!response.IsSuccessStatusCode)
            return BuildLocalEmbedding(text);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        return json.GetProperty("embedding").GetProperty("values").EnumerateArray().Select(x => x.GetSingle()).ToArray();
    }

    private static float[] BuildLocalEmbedding(string text)
    {
        const int dimensions = 384;
        var vector = new float[dimensions];
        var tokens = text.ToLowerInvariant().Split([' ', '\r', '\n', '\t', '.', ',', ';', ':', '!', '?', '-', '/', '\\', '(', ')', '[', ']'], StringSplitOptions.RemoveEmptyEntries);
        foreach (var token in tokens)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            var index = BitConverter.ToUInt16(hash, 0) % dimensions;
            vector[index] += 1f;
        }

        var norm = MathF.Sqrt(vector.Sum(x => x * x));
        if (norm <= 0)
            return vector;

        for (var i = 0; i < vector.Length; i++)
            vector[i] /= norm;

        return vector;
    }
}
