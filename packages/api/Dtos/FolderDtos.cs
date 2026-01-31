using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace NetNotes.Api.Dtos;

/// <summary>
/// Folder payload returned by the API.
/// </summary>
public record FolderResponse(
    [property: SwaggerSchema(Description = "Folder identifier.", Format = "uuid")] Guid Id,
    [property: SwaggerSchema(Description = "Optional parent folder identifier.", Format = "uuid", Nullable = true)] Guid? ParentFolderId,
    [property: SwaggerSchema(Description = "Folder name.")] string Name,
    [property: SwaggerSchema(Description = "UTC timestamp when the folder was created.", Format = "date-time")] DateTimeOffset CreatedAt,
    [property: SwaggerSchema(Description = "UTC timestamp when the folder was last updated.", Format = "date-time")] DateTimeOffset UpdatedAt
);

/// <summary>
/// Request payload for creating a folder.
/// </summary>
public record CreateFolderRequest(
    [Required]
    [property: SwaggerSchema(Description = "Folder name.")] string Name,
    [property: SwaggerSchema(Description = "Optional parent folder identifier.", Format = "uuid", Nullable = true)] Guid? ParentFolderId
);

/// <summary>
/// Request payload for updating a folder.
/// </summary>
public record UpdateFolderRequest(
    [Required]
    [property: SwaggerSchema(Description = "Folder name.")] string Name,
    [property: SwaggerSchema(Description = "Optional parent folder identifier.", Format = "uuid", Nullable = true)] Guid? ParentFolderId
);
