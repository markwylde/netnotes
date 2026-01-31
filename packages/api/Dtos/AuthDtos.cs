using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace NetNotes.Api.Dtos;

/// <summary>
/// Request payload for user registration.
/// </summary>
public record RegisterRequest(
    [Required, EmailAddress]
    [property: SwaggerSchema(Description = "User email address used for login.", Format = "email")] string Email,
    [Required, MinLength(8)]
    [property: SwaggerSchema(Description = "Plain-text password (min 8 characters).", Format = "password")] string Password
);

/// <summary>
/// Request payload for user login.
/// </summary>
public record LoginRequest(
    [Required, EmailAddress]
    [property: SwaggerSchema(Description = "User email address used for login.", Format = "email")] string Email,
    [Required]
    [property: SwaggerSchema(Description = "Plain-text password.", Format = "password")] string Password
);

/// <summary>
/// Minimal user profile returned after authentication.
/// </summary>
public record UserResponse(
    [property: SwaggerSchema(Description = "User identifier.", Format = "uuid")] Guid Id,
    [property: SwaggerSchema(Description = "User email address.", Format = "email")] string Email,
    [property: SwaggerSchema(Description = "UTC timestamp when the user was created.", Format = "date-time")] DateTimeOffset CreatedAt);

/// <summary>
/// Authentication response containing the bearer token and user profile.
/// </summary>
public record AuthResponse(
    [property: SwaggerSchema(Description = "JWT access token to use in the Authorization header.", Format = "jwt")] string Token,
    [property: SwaggerSchema(Description = "Authenticated user profile.")] UserResponse User);
