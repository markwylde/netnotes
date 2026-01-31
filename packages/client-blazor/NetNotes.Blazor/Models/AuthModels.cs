namespace NetNotes.Blazor.Models;

public record UserProfile(Guid Id, string Email, DateTimeOffset CreatedAt);

public record AuthResponse(string Token, UserProfile User);

public record AuthRequest(string Email, string Password);
