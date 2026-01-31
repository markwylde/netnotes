namespace NetNotes.Blazor.Models;

public record TagResponse(
    Guid Id,
    string Name,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

public record TagCreateRequest(string Name);
