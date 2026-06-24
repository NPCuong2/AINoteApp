namespace AINoteApp.Application.Interfaces;

public interface IAiService
{
    Task<string> SummarizeAsync(string content, CancellationToken ct = default);
    Task<string> ContinueWritingAsync(string content, CancellationToken ct = default);
    Task<string> FixGrammarAsync(string content, CancellationToken ct = default);
    Task<string> TranslateAsync(string content, string targetLanguage, CancellationToken ct = default);
    Task<List<string>> SuggestTitlesAsync(string content, CancellationToken ct = default);
    Task<List<string>> AutoTagAsync(string content, CancellationToken ct = default);
    Task<string> GenerateAsync(string prompt, CancellationToken ct = default);
}
