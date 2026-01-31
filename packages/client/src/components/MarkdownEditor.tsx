import { useState } from 'react'
import ReactMarkdown from 'react-markdown'
import type { Note, Tag } from '../types'

type MarkdownEditorProps = {
  note: Note | null
  tags: Tag[]
  onChange: (patch: Partial<Note>) => void
  onToggleTag: (tagId: string) => void
}

export const MarkdownEditor = ({
  note,
  tags,
  onChange,
  onToggleTag,
}: MarkdownEditorProps) => {
  const [view, setView] = useState<'write' | 'preview'>('write')

  if (!note) {
    return (
      <div className="editor-empty">
        <p>Select a note to start editing.</p>
      </div>
    )
  }

  return (
    <div className="editor">
      <div className="editor-header">
        <input
          className="title-input"
          type="text"
          placeholder="Note title"
          value={note.title}
          onChange={(event) => onChange({ title: event.target.value })}
        />
        <div className="view-toggle" role="group" aria-label="Editor view">
          <button
            type="button"
            className={view === 'write' ? 'active' : ''}
            onClick={() => setView('write')}
          >
            Write
          </button>
          <button
            type="button"
            className={view === 'preview' ? 'active' : ''}
            onClick={() => setView('preview')}
          >
            Preview
          </button>
        </div>
      </div>
      <div className="tag-selector">
        <span>Tags</span>
        <div className="tag-pills">
          {tags.length === 0 ? (
            <span className="muted">Create tags to attach.</span>
          ) : (
            tags.map((tag) => {
              const active = note.tagIds.includes(tag.id)
              return (
                <button
                  key={tag.id}
                  type="button"
                  className={`tag-pill ${active ? 'active' : ''}`}
                  aria-pressed={active}
                  onClick={() => onToggleTag(tag.id)}
                >
                  {tag.name}
                </button>
              )
            })
          )}
        </div>
      </div>
      <div className="editor-body">
        {view === 'write' ? (
          <textarea
            className="editor-input"
            placeholder="Write your markdown here..."
            value={note.content}
            onChange={(event) => onChange({ content: event.target.value })}
          />
        ) : (
          <div className="editor-preview">
            <ReactMarkdown>{note.content || 'Start typing to preview.'}</ReactMarkdown>
          </div>
        )}
      </div>
    </div>
  )
}
