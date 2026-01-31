namespace NetNotes.Api.Models;

public class Tag
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public User? User { get; set; }
    public ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();
}
