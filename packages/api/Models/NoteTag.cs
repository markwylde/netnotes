namespace NetNotes.Api.Models;

public class NoteTag
{
    public Guid NoteId { get; set; }
    public Guid TagId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Note? Note { get; set; }
    public Tag? Tag { get; set; }
}
