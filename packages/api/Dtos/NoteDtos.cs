using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace NetNotes.Api.Dtos;

/// <summary>
/// Lightweight representation of a tag attached to a note.
/// </summary>
public record TagSummary(
    [property: SwaggerSchema(Description = "Tag identifier.", Format = "uuid")] Guid Id,
    [property: SwaggerSchema(Description = "Tag label.")] string Name);

/// <summary>
/// Full note payload returned by the API.
/// </summary>
public record NoteResponse(
    [property: SwaggerSchema(Description = "Note identifier.", Format = "uuid")] Guid Id,
    [property: SwaggerSchema(Description = "Optional parent folder identifier.", Format = "uuid", Nullable = true)] Guid? FolderId,
    [property: SwaggerSchema(Description = "Note title.")] string Title,
    [property: SwaggerSchema(Description = "Markdown source content.")] string Content,
    [property: SwaggerSchema(Description = "Rendered HTML content.", Format = "html")] string ContentHtml,
    [property: SwaggerSchema(Description = "UTC timestamp when the note was created.", Format = "date-time")] DateTimeOffset CreatedAt,
    [property: SwaggerSchema(Description = "UTC timestamp when the note was last updated.", Format = "date-time")] DateTimeOffset UpdatedAt,
    [property: SwaggerSchema(Description = "Tags attached to the note.")] IReadOnlyList<TagSummary> Tags
);

/// <summary>
/// Request payload for creating a new note.
/// </summary>
public record CreateNoteRequest(
    [Required]
    [property: SwaggerSchema(Description = "Note title.")] string Title,
    [property: SwaggerSchema(Description = "Markdown content. Optional, defaults to empty.", Nullable = true)] string? Content,
    [property: SwaggerSchema(Description = "Optional folder identifier.", Format = "uuid", Nullable = true)] Guid? FolderId,
    [property: SwaggerSchema(Description = "Optional list of tag identifiers.", Format = "uuid", Nullable = true)] IReadOnlyList<Guid>? TagIds
);

/// <summary>
/// Request payload for updating an existing note.
/// </summary>
public record UpdateNoteRequest(
    [Required]
    [property: SwaggerSchema(Description = "Note title.")] string Title,
    [property: SwaggerSchema(Description = "Markdown content. Optional, defaults to empty.", Nullable = true)] string? Content,
    [property: SwaggerSchema(Description = "Optional folder identifier.", Format = "uuid", Nullable = true)] Guid? FolderId,
    [property: SwaggerSchema(Description = "Optional list of tag identifiers.", Format = "uuid", Nullable = true)] IReadOnlyList<Guid>? TagIds
);
