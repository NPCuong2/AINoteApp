namespace AINoteApp.Domain.Enums;

public enum SourceType
{
    Pdf = 1,
    Docx = 2,
    Pptx = 3,
    Txt = 4,
    Url = 5,
    YouTubeTranscript = 6,
    ImageOcr = 7,
    Text = 8
}

public enum SourceProcessingStatus
{
    Pending = 1,
    Processing = 2,
    Ready = 3,
    Failed = 4
}

public enum ChatMessageRole
{
    System = 1,
    User = 2,
    Assistant = 3
}

public enum AiArtifactType
{
    Summary = 1,
    Faq = 2,
    StudyGuide = 3,
    Timeline = 4,
    Flashcard = 5,
    Mindmap = 6,
    PodcastScript = 7
}
