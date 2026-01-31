using Swashbuckle.AspNetCore.Annotations;

namespace NetNotes.Api.Dtos;

/// <summary>
/// Simple error payload returned for validation and domain failures.
/// </summary>
/// <param name="Message">Human-friendly error message.</param>
public record ApiErrorResponse(
    [property: SwaggerSchema(Description = "Human-friendly error message.")] string Message);
