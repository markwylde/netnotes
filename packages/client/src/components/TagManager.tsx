import { useState } from 'react'
import type { Tag } from '../types'

type TagManagerProps = {
  tags: Tag[]
  onAdd: (name: string) => void
  onRemove: (id: string) => void
}

export const TagManager = ({ tags, onAdd, onRemove }: TagManagerProps) => {
  const [name, setName] = useState('')

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault()
    if (!name.trim()) {
      return
    }
    onAdd(name.trim())
    setName('')
  }

  return (
    <section className="tag-manager">
      <div className="tag-manager-header">
        <h3>Manage tags</h3>
        <form className="tag-form" onSubmit={handleSubmit}>
          <input
            type="text"
            placeholder="New tag"
            value={name}
            onChange={(event) => setName(event.target.value)}
          />
          <button type="submit">Add</button>
        </form>
      </div>
      <div className="tag-list">
        {tags.length === 0 ? (
          <p className="empty">No tags created.</p>
        ) : (
          tags.map((tag) => (
            <div key={tag.id} className="tag-chip">
              <span>{tag.name}</span>
              <button type="button" className="icon-button danger" onClick={() => onRemove(tag.id)}>
                Remove
              </button>
            </div>
          ))
        )}
      </div>
    </section>
  )
}
