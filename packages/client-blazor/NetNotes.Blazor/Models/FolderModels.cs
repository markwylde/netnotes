namespace NetNotes.Blazor.Models;

public record FolderResponse(
    Guid Id,
    Guid? ParentFolderId,
    string Name,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

public record FolderUpdateRequest(string Name, Guid? ParentFolderId);
