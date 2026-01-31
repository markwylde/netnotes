using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace NetNotes.Api.Dtos;

/// <summary>
/// Tag payload returned by the API.
/// </summary>
public record TagResponse(
    [property: SwaggerSchema(Description = "Tag identifier.", Format = "uuid")] Guid Id,
    [property: SwaggerSchema(Description = "Tag label.")] string Name,
    [property: SwaggerSchema(Description = "UTC timestamp when the tag was created.", Format = "date-time")] DateTimeOffset CreatedAt,
    [property: SwaggerSchema(Description = "UTC timestamp when the tag was last updated.", Format = "date-time")] DateTimeOffset UpdatedAt);

/// <summary>
/// Request payload for creating a tag.
/// </summary>
public record CreateTagRequest(
    [Required]
    [property: SwaggerSchema(Description = "Tag label.")] string Name);

/// <summary>
/// Request payload for updating a tag.
/// </summary>
public record UpdateTagRequest(
    [Required]
    [property: SwaggerSchema(Description = "Tag label.")] string Name);
