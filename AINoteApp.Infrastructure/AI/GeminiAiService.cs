using System.Net.Http.Json;
using System.Text.Json;
using System.Net;
using AINoteApp.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AINoteApp.Infrastructure.AI;

public class GeminiAiService : IAiService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private const string BaseUrl =
        "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

    public GeminiAiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["GoogleAI:ApiKey"] ?? string.Empty;
    }

    private async Task<string> CallGeminiAsync(string prompt, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            return BuildLocalFallback(prompt);

        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } }
        };
        var response = await _http.PostAsJsonAsync($"{BaseUrl}?key={_apiKey}", body, ct);
        if (!response.IsSuccessStatusCode)
            return BuildLocalFallback(prompt);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        return json.GetProperty("candidates")[0]
                   .GetProperty("content").GetProperty("parts")[0]
                   .GetProperty("text").GetString() ?? string.Empty;
    }

    public Task<string> SummarizeAsync(string content, CancellationToken ct = default)
        => CallGeminiAsync(
            $"Tóm tắt nội dung sau bằng tiếng Việt, ngắn gọn súc tích:\n\n{content}", ct);

    public Task<string> ContinueWritingAsync(string content, CancellationToken ct = default)
        => CallGeminiAsync(
            $"Hãy viết tiếp nội dung sau tự nhiên, cùng phong cách:\n\n{content}", ct);

    public Task<string> FixGrammarAsync(string content, CancellationToken ct = default)
        => CallGeminiAsync(
            $"Sửa lỗi chính tả và ngữ pháp tiếng Việt, chỉ trả về văn bản đã sửa:\n\n{content}", ct);

    public Task<string> TranslateAsync(string content, string targetLanguage, CancellationToken ct = default)
        => CallGeminiAsync(
            $"Dịch văn bản sau sang {targetLanguage}, chỉ trả về bản dịch:\n\n{content}", ct);

    public async Task<List<string>> SuggestTitlesAsync(string content, CancellationToken ct = default)
    {
        var result = await CallGeminiAsync(
            $"Gợi ý 5 tiêu đề cho nội dung sau, mỗi tiêu đề một dòng, không đánh số:\n\n{content}", ct);
        return result.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                     .Take(5).Select(t => t.Trim()).ToList();
    }

    public async Task<List<string>> AutoTagAsync(string content, CancellationToken ct = default)
    {
        var result = await CallGeminiAsync(
            $"Gợi ý 5 tag phù hợp cho nội dung, mỗi tag một dòng, chữ thường, không dấu:\n\n{content}", ct);
        return result.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                     .Take(5).Select(t => t.Trim().ToLower()).ToList();
    }
    public Task<string> GenerateAsync(string prompt, CancellationToken ct = default)
        => CallGeminiAsync(prompt, ct);

    private static string BuildLocalFallback(string prompt)
    {
        var normalized = WebUtility.HtmlEncode(prompt.Length > 1800 ? prompt[..1800] : prompt);
        return "AI service is not configured or did not respond. Local fallback based on the supplied content:\n\n" + normalized;
    }
}
