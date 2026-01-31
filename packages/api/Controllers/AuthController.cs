using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetNotes.Api.Data;
using NetNotes.Api.Dtos;
using NetNotes.Api.Models;
using NetNotes.Api.Services;

namespace NetNotes.Api.Controllers;

/// <summary>
/// Authentication endpoints for registering and logging in users.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[Tags("Authentication")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(AppDbContext db, IPasswordHasher<User> passwordHasher, JwtTokenService jwtTokenService)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    /// <param name="request">Registration payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>JWT token and user profile.</returns>
    /// <response code="200">User registered successfully.</response>
    /// <response code="409">Email already registered.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existing = await _db.Users.AsNoTracking()
            .AnyAsync(user => user.Email == normalizedEmail, cancellationToken);

        if (existing)
        {
            return Conflict(new ApiErrorResponse("Email already registered."));
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenService.CreateToken(user);

        return Ok(new AuthResponse(token, new UserResponse(user.Id, user.Email, user.CreatedAt)));
    }

    /// <summary>
    /// Authenticate a user and return a JWT bearer token.
    /// </summary>
    /// <param name="request">Login payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>JWT token and user profile.</returns>
    /// <response code="200">Login successful.</response>
    /// <response code="401">Invalid credentials.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return Unauthorized(new ApiErrorResponse("Invalid credentials."));
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ApiErrorResponse("Invalid credentials."));
        }

        var token = _jwtTokenService.CreateToken(user);
        return Ok(new AuthResponse(token, new UserResponse(user.Id, user.Email, user.CreatedAt)));
    }
}
