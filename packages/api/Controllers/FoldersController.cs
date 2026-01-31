using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetNotes.Api.Data;
using NetNotes.Api.Dtos;
using NetNotes.Api.Models;
using NetNotes.Api.Services;

namespace NetNotes.Api.Controllers;

/// <summary>
/// Manage folder hierarchy for organizing notes.
/// </summary>
[ApiController]
[Authorize]
[Route("api/folders")]
[Produces("application/json")]
[Tags("Folders")]
public class FoldersController : ControllerBase
{
    private readonly AppDbContext _db;

    public FoldersController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// List all folders for the authenticated user.
    /// </summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Collection of folders ordered by name.</returns>
    /// <response code="200">Folders retrieved successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FolderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<FolderResponse>>> GetFolders(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var folders = await _db.Folders.AsNoTracking()
            .Where(folder => folder.UserId == userId)
            .OrderBy(folder => folder.Name)
            .Select(folder => new FolderResponse(folder.Id, folder.ParentFolderId, folder.Name, folder.CreatedAt, folder.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(folders);
    }

    /// <summary>
    /// Retrieve a single folder by identifier.
    /// </summary>
    /// <param name="id">Folder identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The requested folder.</returns>
    /// <response code="200">Folder retrieved successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Folder not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FolderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FolderResponse>> GetFolder(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var folder = await _db.Folders.AsNoTracking()
            .Where(f => f.UserId == userId && f.Id == id)
            .Select(f => new FolderResponse(f.Id, f.ParentFolderId, f.Name, f.CreatedAt, f.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (folder is null)
        {
            return NotFound();
        }

        return Ok(folder);
    }

    /// <summary>
    /// Create a new folder.
    /// </summary>
    /// <param name="request">Folder creation payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The newly created folder.</returns>
    /// <response code="201">Folder created successfully.</response>
    /// <response code="400">Parent folder reference is invalid.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    [HttpPost]
    [ProducesResponseType(typeof(FolderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<FolderResponse>> CreateFolder(CreateFolderRequest request, CancellationToken cancellationToken)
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

        if (request.ParentFolderId.HasValue)
        {
            var parentExists = await _db.Folders.AnyAsync(folder => folder.Id == request.ParentFolderId && folder.UserId == userId, cancellationToken);
            if (!parentExists)
            {
                return BadRequest(new ApiErrorResponse("Parent folder not found."));
            }
        }

        var folder = new Folder
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ParentFolderId = request.ParentFolderId,
            Name = request.Name
        };

        _db.Folders.Add(folder);
        await _db.SaveChangesAsync(cancellationToken);

        var response = new FolderResponse(folder.Id, folder.ParentFolderId, folder.Name, folder.CreatedAt, folder.UpdatedAt);
        return CreatedAtAction(nameof(GetFolder), new { id = folder.Id }, response);
    }

    /// <summary>
    /// Update an existing folder.
    /// </summary>
    /// <param name="id">Folder identifier.</param>
    /// <param name="request">Folder update payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The updated folder.</returns>
    /// <response code="200">Folder updated successfully.</response>
    /// <response code="400">Parent folder reference is invalid.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Folder not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(FolderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FolderResponse>> UpdateFolder(Guid id, UpdateFolderRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (request.ParentFolderId == id)
        {
            return BadRequest(new ApiErrorResponse("Folder cannot be its own parent."));
        }

        if (request.ParentFolderId.HasValue)
        {
            var parentExists = await _db.Folders.AnyAsync(folder => folder.Id == request.ParentFolderId && folder.UserId == userId, cancellationToken);
            if (!parentExists)
            {
                return BadRequest(new ApiErrorResponse("Parent folder not found."));
            }
        }

        var folder = await _db.Folders.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
        if (folder is null)
        {
            return NotFound();
        }

        folder.Name = request.Name;
        folder.ParentFolderId = request.ParentFolderId;

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new FolderResponse(folder.Id, folder.ParentFolderId, folder.Name, folder.CreatedAt, folder.UpdatedAt));
    }

    /// <summary>
    /// Delete a folder.
    /// </summary>
    /// <param name="id">Folder identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="204">Folder deleted successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Folder not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFolder(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var folder = await _db.Folders.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
        if (folder is null)
        {
            return NotFound();
        }

        _db.Folders.Remove(folder);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
