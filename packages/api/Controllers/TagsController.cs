using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetNotes.Api.Data;
using NetNotes.Api.Dtos;
using NetNotes.Api.Models;
using NetNotes.Api.Services;

namespace NetNotes.Api.Controllers;

/// <summary>
/// Manage tags for labeling notes.
/// </summary>
[ApiController]
[Authorize]
[Route("api/tags")]
[Produces("application/json")]
[Tags("Tags")]
public class TagsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TagsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// List all tags for the authenticated user.
    /// </summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Collection of tags ordered by name.</returns>
    /// <response code="200">Tags retrieved successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TagResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<TagResponse>>> GetTags(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var tags = await _db.Tags.AsNoTracking()
            .Where(tag => tag.UserId == userId)
            .OrderBy(tag => tag.Name)
            .Select(tag => new TagResponse(tag.Id, tag.Name, tag.CreatedAt, tag.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(tags);
    }

    /// <summary>
    /// Retrieve a single tag by identifier.
    /// </summary>
    /// <param name="id">Tag identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The requested tag.</returns>
    /// <response code="200">Tag retrieved successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Tag not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TagResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TagResponse>> GetTag(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var tag = await _db.Tags.AsNoTracking()
            .Where(t => t.UserId == userId && t.Id == id)
            .Select(t => new TagResponse(t.Id, t.Name, t.CreatedAt, t.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (tag is null)
        {
            return NotFound();
        }

        return Ok(tag);
    }

    /// <summary>
    /// Create a new tag.
    /// </summary>
    /// <param name="request">Tag creation payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The newly created tag.</returns>
    /// <response code="201">Tag created successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="409">Tag name already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TagResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TagResponse>> CreateTag(CreateTagRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId == Guid.Empty)
        {
            return Unauthorized(new ApiErrorResponse("Invalid token."));
        }
        var userExists = await _db.Users.AnyAsync(user => user.Id == userId, cancellationToken);
        if (!userExists)
        {
            return Unauthorized(new ApiErrorResponse("User not found. Please log in again."));
        }
        var name = request.Name.Trim();

        var exists = await _db.Tags.AnyAsync(tag => tag.UserId == userId && tag.Name == name, cancellationToken);
        if (exists)
        {
            return Conflict(new ApiErrorResponse("Tag already exists."));
        }

        var tagEntity = new Tag
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name
        };

        _db.Tags.Add(tagEntity);
        await _db.SaveChangesAsync(cancellationToken);

        var response = new TagResponse(tagEntity.Id, tagEntity.Name, tagEntity.CreatedAt, tagEntity.UpdatedAt);
        return CreatedAtAction(nameof(GetTag), new { id = tagEntity.Id }, response);
    }

    /// <summary>
    /// Update an existing tag.
    /// </summary>
    /// <param name="id">Tag identifier.</param>
    /// <param name="request">Tag update payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The updated tag.</returns>
    /// <response code="200">Tag updated successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Tag not found.</response>
    /// <response code="409">Tag name already exists.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TagResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TagResponse>> UpdateTag(Guid id, UpdateTagRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
        if (tag is null)
        {
            return NotFound();
        }

        var name = request.Name.Trim();
        var exists = await _db.Tags.AnyAsync(t => t.UserId == userId && t.Name == name && t.Id != id, cancellationToken);
        if (exists)
        {
            return Conflict(new ApiErrorResponse("Tag already exists."));
        }

        tag.Name = name;
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new TagResponse(tag.Id, tag.Name, tag.CreatedAt, tag.UpdatedAt));
    }

    /// <summary>
    /// Delete a tag.
    /// </summary>
    /// <param name="id">Tag identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="204">Tag deleted successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Tag not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTag(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
        if (tag is null)
        {
            return NotFound();
        }

        _db.Tags.Remove(tag);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
