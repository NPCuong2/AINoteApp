using AINoteApp.Application.DTOs.Notebook;
namespace AINoteApp.Application.Interfaces;

public interface INotebookLmService
{
    Task<SourceDto> CreateSourceAsync(Guid userId, CreateSourceRequest request, CancellationToken ct = default);
    Task<SourceDto> UploadSourceAsync(Guid userId, Stream stream, string fileName, long length, NotebookSourceType type, string? folder, IReadOnlyList<string>? labels, string? topic, string? language, CancellationToken ct = default);
    Task<IReadOnlyList<SourceDto>> GetSourcesAsync(Guid userId, string? folder, string? label, string? topic, CancellationToken ct = default);
    Task<SourceDto?> GetSourceAsync(Guid userId, Guid sourceId, CancellationToken ct = default);
    Task<IReadOnlyList<SourceChunkDto>> GetSourceChunksAsync(Guid userId, Guid sourceId, CancellationToken ct = default);
    Task<SourceDto?> UpdateSourceAsync(Guid userId, Guid sourceId, UpdateSourceRequest request, CancellationToken ct = default);
    Task<bool> DeleteSourceAsync(Guid userId, Guid sourceId, CancellationToken ct = default);
    Task<SourceDto?> RefreshSourceAsync(Guid userId, Guid sourceId, CancellationToken ct = default);
    Task<ChatResponseDto> ChatAsync(Guid userId, ChatRequest request, CancellationToken ct = default);
    Task<StudyArtifactDto> GenerateStudyArtifactAsync(Guid userId, StudyArtifactRequest request, CancellationToken ct = default);
    Task<AudioOverviewDto> GenerateAudioOverviewAsync(Guid userId, AudioOverviewRequest request, CancellationToken ct = default);
    Task<ChatResponseDto> AskAudioAsync(Guid userId, InteractiveAudioRequest request, CancellationToken ct = default);
    Task<VideoOverviewDto> GenerateVideoOverviewAsync(Guid userId, VideoOverviewRequest request, CancellationToken ct = default);
    Task<MindMapDto> GenerateMindMapAsync(Guid userId, IReadOnlyList<Guid>? sourceIds, string? language, CancellationToken ct = default);
    Task<ResearchReportDto> ResearchAsync(Guid userId, ResearchRequest request, CancellationToken ct = default);
    Task<DataAnalysisDto> AnalyzeDataAsync(Guid userId, DataAnalysisRequest request, CancellationToken ct = default);
    Task<ExportDto> ExportAsync(Guid userId, ExportRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<NotebookMemberDto>> ShareAsync(Guid userId, ShareNotebookRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<NotebookMemberDto>> GetMembersAsync(Guid userId, CancellationToken ct = default);
    Task<SourceDto?> TranslateSourceAsync(Guid userId, TranslateSourceRequest request, CancellationToken ct = default);
}

