using System.IO.Compression;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Enums;
using Microsoft.Extensions.Configuration;
using UglyToad.PdfPig;

namespace AINoteApp.Infrastructure.Notebook;

public class DocumentIngestionService : IDocumentIngestionService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public DocumentIngestionService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<string> ExtractTextAsync(Stream stream, string fileName, string? contentType, SourceType type, CancellationToken ct = default)
    {
        return type switch
        {
            SourceType.Pdf => ExtractPdf(stream),
            SourceType.Docx => ExtractOpenXml(stream, "word/document.xml"),
            SourceType.Pptx => ExtractOpenXml(stream, "ppt/slides/"),
            SourceType.ImageOcr => await ExtractImageOcrAsync(stream, contentType ?? GuessImageContentType(fileName), ct),
            _ => await ReadTextAsync(stream, ct)
        };
    }

    public async Task<string> ExtractUrlAsync(string url, CancellationToken ct = default)
    {
        var html = await _httpClientFactory.CreateClient().GetStringAsync(url, ct);
        return StripMarkup(html);
    }

    public async Task<string> ExtractYouTubeTranscriptAsync(string transcriptOrUrl, CancellationToken ct = default)
    {
        if (Uri.TryCreate(transcriptOrUrl, UriKind.Absolute, out var uri))
            return StripMarkup(await _httpClientFactory.CreateClient().GetStringAsync(uri, ct));

        return transcriptOrUrl;
    }

    private static string ExtractPdf(Stream stream)
    {
        using var document = PdfDocument.Open(stream);
        return string.Join("\n\n", document.GetPages().Select(page => page.Text));
    }

    private static string ExtractOpenXml(Stream stream, string pathPrefix)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
        var entries = archive.Entries
            .Where(e => e.FullName.StartsWith(pathPrefix, StringComparison.OrdinalIgnoreCase) && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.FullName)
            .ToList();

        if (entries.Count == 0)
            entries = archive.Entries.Where(e => e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)).Take(30).ToList();

        var builder = new StringBuilder();
        foreach (var entry in entries)
        {
            using var reader = new StreamReader(entry.Open());
            builder.AppendLine(StripMarkup(reader.ReadToEnd()));
        }

        return builder.ToString();
    }

    private async Task<string> ExtractImageOcrAsync(Stream stream, string contentType, CancellationToken ct)
    {
        var apiKey = _configuration["GoogleAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("GoogleAI:ApiKey is required for image OCR.");

        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, ct);
        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = "Extract all readable text from this image. Return plain text only." },
                        new { inline_data = new { mime_type = contentType, data = Convert.ToBase64String(ms.ToArray()) } }
                    }
                }
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={apiKey}";
        var response = await _httpClientFactory.CreateClient().PostAsJsonAsync(url, body, ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        return json.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? string.Empty;
    }

    private static async Task<string> ReadTextAsync(Stream stream, CancellationToken ct)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await reader.ReadToEndAsync(ct);
    }

    private static string StripMarkup(string input)
    {
        var withoutScript = Regex.Replace(input, "<(script|style)[\\s\\S]*?</\\1>", " ", RegexOptions.IgnoreCase);
        return Regex.Replace(Regex.Replace(withoutScript, "<[^>]+>", " "), "\\s+", " ").Trim();
    }

    private static string GuessImageContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            _ => "image/png"
        };
    }
}
