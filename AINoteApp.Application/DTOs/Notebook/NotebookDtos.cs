namespace AINoteApp.Application.DTOs.Notebook;

public enum NotebookSourceType { Pdf, Word, GoogleDocs, PowerPoint, GoogleSlides, WebsiteUrl, YouTubeVideo, Text, Audio, GoogleDrive }
public enum StudyArtifactType { SummaryShort, SummaryDetailed, StudyGuide, Faq, Timeline, Glossary, BriefingDocument, Flashcards, Quiz, LearningGuide }
public enum OverviewMode { Brief, Standard, DeepDive, Critique, Debate }
public enum ExportFormat { Txt, Docx, Pdf, Pptx, Xlsx, Csv, Json, Svg, Mp3 }
public enum NotebookRole { Viewer, Commenter, Editor }

public record CreateSourceRequest(string Title, NotebookSourceType Type, string? Content, string? ExternalUrl, string? Folder, IReadOnlyList<string>? Labels, string? Topic, string? Language);
public record SourceDto(Guid Id, string Title, NotebookSourceType Type, string? ExternalUrl, string? Folder, IReadOnlyList<string> Labels, string? Topic, string Language, DateTime CreatedAt, DateTime UpdatedAt, DateTime? LastSyncedAt, bool IsSyncEnabled, int ChunkCount, long SizeBytes);
public record SourceChunkDto(Guid Id, Guid SourceId, int Index, string Text, string? Locator);
public record UpdateSourceRequest(string? Title, string? Folder, IReadOnlyList<string>? Labels, string? Topic, bool? IsSyncEnabled);
public record ChatRequest(string Question, IReadOnlyList<Guid>? SourceIds, string? Language);
public record CitationDto(Guid SourceId, Guid ChunkId, string SourceTitle, string? Locator, string Snippet);
public record ChatResponseDto(string Answer, IReadOnlyList<CitationDto> Citations, IReadOnlyList<Guid> UsedSourceIds);
public record StudyArtifactRequest(StudyArtifactType Type, IReadOnlyList<Guid>? SourceIds, string? Language, string? Focus);
public record StudyArtifactDto(StudyArtifactType Type, string Title, string Content, IReadOnlyList<CitationDto> Citations);
public record AudioOverviewRequest(IReadOnlyList<Guid>? SourceIds, OverviewMode Mode, string? Focus, int? LengthMinutes, string? Language);
public record AudioOverviewDto(Guid Id, OverviewMode Mode, string Title, string Script, string DownloadFileName, string Language, int LengthMinutes);
public record InteractiveAudioRequest(Guid AudioOverviewId, string Question, string? Language);
public record VideoOverviewRequest(IReadOnlyList<Guid>? SourceIds, OverviewMode Mode, string? Focus, int? SlideCount, string? Language, bool Cinematic);
public record VideoSlideDto(int Index, string Title, string Narration, string VisualPrompt);
public record VideoOverviewDto(Guid Id, string Title, IReadOnlyList<VideoSlideDto> Slides, string Language, bool Cinematic);
public record MindMapNodeDto(string Id, string Label, IReadOnlyList<MindMapNodeDto> Children, IReadOnlyList<CitationDto> Citations);
public record MindMapDto(Guid Id, string Title, MindMapNodeDto Root);
public record ResearchRequest(string Query, int? MaxSources, string? Language);
public record ResearchSourceDto(string Title, string Url, string Reliability, string Attribution);
public record ResearchReportDto(string Query, string Summary, IReadOnlyList<ResearchSourceDto> Sources);
public record DataAnalysisRequest(string Data, string? Format, string? Goal, string? Language);
public record DataAnalysisDto(string Summary, IReadOnlyList<string> Columns, IReadOnlyList<Dictionary<string, string>> PreviewRows, string ChartSvg, string DashboardHtml);
public record ExportRequest(ExportFormat Format, string Title, string Content);
public record ExportDto(string FileName, string ContentType, string Base64Content);
public record ShareNotebookRequest(Guid TargetUserId, NotebookRole Role);
public record NotebookMemberDto(Guid UserId, NotebookRole Role, DateTime JoinedAt, int ViewCount);
public record TranslateSourceRequest(Guid SourceId, string TargetLanguage);
