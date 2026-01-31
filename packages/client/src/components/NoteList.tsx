import type { Note } from '../types'
import { formatDate } from '../utils'

type NoteListProps = {
  notes: Note[]
  selectedId: string | null
  onSelect: (id: string) => void
  onAdd: () => void
  onRemove: (id: string) => void
}

export const NoteList = ({
  notes,
  selectedId,
  onSelect,
  onAdd,
  onRemove,
}: NoteListProps) => (
  <div className="panel-content">
    <div className="panel-header">
      <h2>Notes</h2>
      <button type="button" className="primary" onClick={onAdd}>
        New note
      </button>
    </div>
    <div className="note-list">
      {notes.length === 0 ? (
        <p className="empty">No notes yet.</p>
      ) : (
        notes.map((note) => (
          <div
            key={note.id}
            className={`note-row ${selectedId === note.id ? 'active' : ''}`}
          >
            <button
              type="button"
              className="note-card"
              onClick={() => onSelect(note.id)}
            >
              <div>
                <h3>{note.title || 'Untitled note'}</h3>
                <span>{formatDate(note.updatedAt)}</span>
              </div>
            </button>
            <button
              type="button"
              className="icon-button danger"
              onClick={() => onRemove(note.id)}
            >
              Delete
            </button>
          </div>
        ))
      )}
    </div>
  </div>
)
