namespace NetNotes.Blazor.Models;

public record TagSummary(Guid Id, string Name);

public record NoteResponse(
    Guid Id,
    Guid? FolderId,
    string Title,
    string Content,
    string ContentHtml,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<TagSummary> Tags
);

public record NoteCreateRequest(
    string Title,
    string? Content,
    Guid? FolderId,
    IReadOnlyList<Guid>? TagIds
);

public record NoteUpdateRequest(
    string Title,
    string? Content,
    Guid? FolderId,
    IReadOnlyList<Guid>? TagIds
);
