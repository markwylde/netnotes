using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetNotes.Api.Data;
using NetNotes.Api.Dtos;
using NetNotes.Api.Models;
using NetNotes.Api.Services;

namespace NetNotes.Api.Controllers;

/// <summary>
/// Manage notes and their associated tags.
/// </summary>
[ApiController]
[Authorize]
[Route("api/notes")]
[Produces("application/json")]
[Tags("Notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// List notes for the authenticated user.
    /// </summary>
    /// <param name="folderId">Optional folder identifier to filter notes.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Collection of notes ordered by most recently updated.</returns>
    /// <response code="200">Notes retrieved successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NoteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<NoteResponse>>> GetNotes([FromQuery] Guid? folderId, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var query = _db.Notes.AsNoTracking()
            .Where(note => note.UserId == userId);

        if (folderId.HasValue)
        {
            query = query.Where(note => note.FolderId == folderId);
        }

        var notes = await query
            .Include(note => note.NoteTags)
            .ThenInclude(noteTag => noteTag.Tag)
            .OrderByDescending(note => note.UpdatedAt)
            .Select(note => new NoteResponse(
                note.Id,
                note.FolderId,
                note.Title,
                note.Content,
                note.ContentHtml,
                note.CreatedAt,
                note.UpdatedAt,
                note.NoteTags.Select(noteTag => new TagSummary(noteTag.TagId, noteTag.Tag!.Name)).ToList()
            ))
            .ToListAsync(cancellationToken);

        return Ok(notes);
    }

    /// <summary>
    /// Retrieve a single note by identifier.
    /// </summary>
    /// <param name="id">Note identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The requested note.</returns>
    /// <response code="200">Note retrieved successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Note not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NoteResponse>> GetNote(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var note = await _db.Notes.AsNoTracking()
            .Where(n => n.UserId == userId && n.Id == id)
            .Include(n => n.NoteTags)
            .ThenInclude(noteTag => noteTag.Tag)
            .Select(n => new NoteResponse(
                n.Id,
                n.FolderId,
                n.Title,
                n.Content,
                n.ContentHtml,
                n.CreatedAt,
                n.UpdatedAt,
                n.NoteTags.Select(noteTag => new TagSummary(noteTag.TagId, noteTag.Tag!.Name)).ToList()
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (note is null)
        {
            return NotFound();
        }

        return Ok(note);
    }

    /// <summary>
    /// Create a new note.
    /// </summary>
    /// <param name="request">Note creation payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The newly created note.</returns>
    /// <response code="201">Note created successfully.</response>
    /// <response code="400">Folder or tag references are invalid.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    [HttpPost]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NoteResponse>> CreateNote(CreateNoteRequest request, CancellationToken cancellationToken)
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

        if (request.FolderId.HasValue)
        {
            var folderExists = await _db.Folders.AnyAsync(folder => folder.Id == request.FolderId && folder.UserId == userId, cancellationToken);
            if (!folderExists)
            {
                return BadRequest(new ApiErrorResponse("Folder not found."));
            }
        }

        var tagIds = request.TagIds?.Distinct().ToList() ?? new List<Guid>();
        if (tagIds.Count > 0)
        {
            var tagCount = await _db.Tags.CountAsync(tag => tag.UserId == userId && tagIds.Contains(tag.Id), cancellationToken);
            if (tagCount != tagIds.Count)
            {
                return BadRequest(new ApiErrorResponse("One or more tags not found."));
            }
        }

        var note = new Note
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FolderId = request.FolderId,
            Title = request.Title,
            Content = request.Content ?? string.Empty,
            ContentHtml = MarkdownRenderer.ToHtml(request.Content)
        };

        foreach (var tagId in tagIds)
        {
            note.NoteTags.Add(new NoteTag { NoteId = note.Id, TagId = tagId });
        }

        _db.Notes.Add(note);
        await _db.SaveChangesAsync(cancellationToken);

        var response = await MapNoteResponse(note.Id, userId, cancellationToken);
        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, response);
    }

    /// <summary>
    /// Update an existing note.
    /// </summary>
    /// <param name="id">Note identifier.</param>
    /// <param name="request">Note update payload.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The updated note.</returns>
    /// <response code="200">Note updated successfully.</response>
    /// <response code="400">Folder or tag references are invalid.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Note not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NoteResponse>> UpdateNote(Guid id, UpdateNoteRequest request, CancellationToken cancellationToken)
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

        if (request.FolderId.HasValue)
        {
            var folderExists = await _db.Folders.AnyAsync(folder => folder.Id == request.FolderId && folder.UserId == userId, cancellationToken);
            if (!folderExists)
            {
                return BadRequest(new ApiErrorResponse("Folder not found."));
            }
        }

        var note = await _db.Notes
            .Include(n => n.NoteTags)
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, cancellationToken);

        if (note is null)
        {
            return NotFound();
        }

        var tagIds = request.TagIds?.Distinct().ToList() ?? new List<Guid>();
        if (tagIds.Count > 0)
        {
            var tagCount = await _db.Tags.CountAsync(tag => tag.UserId == userId && tagIds.Contains(tag.Id), cancellationToken);
            if (tagCount != tagIds.Count)
            {
                return BadRequest(new ApiErrorResponse("One or more tags not found."));
            }
        }

        note.Title = request.Title;
        note.Content = request.Content ?? string.Empty;
        note.ContentHtml = MarkdownRenderer.ToHtml(request.Content);
        note.FolderId = request.FolderId;

        var existingTags = note.NoteTags.Select(nt => nt.TagId).ToHashSet();
        var desiredTags = tagIds.ToHashSet();

        var toRemove = note.NoteTags.Where(nt => !desiredTags.Contains(nt.TagId)).ToList();
        if (toRemove.Count > 0)
        {
            _db.NoteTags.RemoveRange(toRemove);
        }

        foreach (var tagId in desiredTags)
        {
            if (!existingTags.Contains(tagId))
            {
                note.NoteTags.Add(new NoteTag { NoteId = note.Id, TagId = tagId });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);

        var response = await MapNoteResponse(note.Id, userId, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Delete a note.
    /// </summary>
    /// <param name="id">Note identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="204">Note deleted successfully.</response>
    /// <response code="401">Missing or invalid bearer token.</response>
    /// <response code="404">Note not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteNote(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, cancellationToken);
        if (note is null)
        {
            return NotFound();
        }

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private async Task<NoteResponse> MapNoteResponse(Guid noteId, Guid userId, CancellationToken cancellationToken)
    {
        var note = await _db.Notes.AsNoTracking()
            .Where(n => n.Id == noteId && n.UserId == userId)
            .Include(n => n.NoteTags)
            .ThenInclude(noteTag => noteTag.Tag)
            .FirstAsync(cancellationToken);

        return new NoteResponse(
            note.Id,
            note.FolderId,
            note.Title,
            note.Content,
            note.ContentHtml,
            note.CreatedAt,
            note.UpdatedAt,
            note.NoteTags.Select(noteTag => new TagSummary(noteTag.TagId, noteTag.Tag!.Name)).ToList()
        );
    }
}
