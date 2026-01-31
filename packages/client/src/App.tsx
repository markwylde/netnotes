import { useEffect, useMemo, useRef, useState } from 'react'
import './App.css'
import { AuthPanel } from './components/AuthPanel'
import { FolderTree } from './components/FolderTree'
import { MarkdownEditor } from './components/MarkdownEditor'
import { NoteList } from './components/NoteList'
import { TagManager } from './components/TagManager'
import {
  clearStoredEmail,
  clearStoredToken,
  getStoredEmail,
  getStoredToken,
  setStoredEmail,
  setStoredToken,
} from './api/client'
import type { Folder, Note, Tag } from './types'
import { createFolder, deleteFolder, listFolders } from './api/folders'
import { createTag, deleteTag, listTags } from './api/tags'
import { createNote, deleteNote, listNotes, updateNote } from './api/notes'

function App() {
  const [token, setToken] = useState(getStoredToken())
  const [email, setEmail] = useState(getStoredEmail())
  const [folders, setFolders] = useState<Folder[]>([])
  const [tags, setTags] = useState<Tag[]>([])
  const [notes, setNotes] = useState<Note[]>([])
  const [selectedFolderId, setSelectedFolderId] = useState<string | null>(null)
  const [selectedNoteId, setSelectedNoteId] = useState<string | null>(null)
  const [newFolderName, setNewFolderName] = useState('')
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const saveTimeoutRef = useRef<number | null>(null)
  const noteVersionRef = useRef<Record<string, number>>({})

  useEffect(
    () => () => {
      if (saveTimeoutRef.current) {
        window.clearTimeout(saveTimeoutRef.current)
      }
    },
    [],
  )

  const visibleNotes = useMemo(() => {
    if (!selectedFolderId) {
      return notes
    }
    return notes.filter((note) => note.folderId === selectedFolderId)
  }, [notes, selectedFolderId])

  const selectedNote = notes.find((note) => note.id === selectedNoteId) ?? null

  useEffect(() => {
    if (!token) {
      return
    }

    let isActive = true
    setLoading(true)
    setError('')

    Promise.all([listFolders(token), listTags(token), listNotes(token)])
      .then(([folderResults, tagResults, noteResults]) => {
        if (!isActive) {
          return
        }
        setFolders(folderResults)
        setTags(tagResults)
        setNotes(noteResults)
        noteVersionRef.current = Object.fromEntries(
          noteResults.map((note) => [note.id, 0]),
        )
        setSelectedNoteId(noteResults[0]?.id ?? null)
      })
      .catch((err) => {
        if (!isActive) {
          return
        }
        const message =
          typeof err === 'object' && err && 'message' in err
            ? String(err.message)
            : 'Failed to load data.'
        setError(message)
      })
      .finally(() => {
        if (!isActive) {
          return
        }
        setLoading(false)
      })

    return () => {
      isActive = false
    }
  }, [token])

  useEffect(() => {
    if (!selectedNoteId) {
      if (visibleNotes.length > 0) {
        setSelectedNoteId(visibleNotes[0].id)
      }
      return
    }

    const stillVisible = visibleNotes.some((note) => note.id === selectedNoteId)
    if (!stillVisible) {
      setSelectedNoteId(visibleNotes[0]?.id ?? null)
    }
  }, [selectedNoteId, visibleNotes])

  const handleAuthSuccess = (newToken: string, userEmail: string) => {
    setToken(newToken)
    setEmail(userEmail)
    setStoredToken(newToken)
    setStoredEmail(userEmail)
  }

  const handleLogout = () => {
    setToken('')
    setEmail('')
    setFolders([])
    setTags([])
    setNotes([])
    setSelectedFolderId(null)
    setSelectedNoteId(null)
    noteVersionRef.current = {}
    clearStoredToken()
    clearStoredEmail()
  }

  const handleAddFolder = async () => {
    const trimmed = newFolderName.trim()
    if (!trimmed || !token) {
      return
    }
    setError('')

    try {
      const folder = await createFolder(token, {
        name: trimmed,
        parentFolderId: selectedFolderId,
      })
      setFolders((prev) => [...prev, folder])
      setNewFolderName('')
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Failed to create folder.'
      setError(message)
    }
  }

  const handleAddNote = async () => {
    if (!token) {
      return
    }
    setError('')
    setSaving(true)

    try {
      const note = await createNote(token, {
        title: 'Untitled note',
        content: '',
        folderId: selectedFolderId,
        tagIds: [],
      })
      setNotes((prev) => [note, ...prev])
      noteVersionRef.current[note.id] = 0
      setSelectedNoteId(note.id)
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Failed to create note.'
      setError(message)
    } finally {
      setSaving(false)
    }
  }

  const collectFolderIds = (rootId: string) => {
    const pending = [rootId]
    const collected = new Set<string>()
    while (pending.length > 0) {
      const current = pending.pop()
      if (!current || collected.has(current)) {
        continue
      }
      collected.add(current)
      folders
        .filter((folder) => folder.parentId === current)
        .forEach((child) => pending.push(child.id))
    }
    return collected
  }

  const handleRemoveFolder = async (id: string) => {
    if (!token) {
      return
    }
    const confirmDelete = window.confirm(
      'Delete this folder and its subfolders? Notes inside will move to All Notes.',
    )
    if (!confirmDelete) {
      return
    }

    setError('')
    setSaving(true)

    try {
      await deleteFolder(token, id)
      const folderIds = collectFolderIds(id)
      setFolders((prev) => prev.filter((folder) => !folderIds.has(folder.id)))
      setNotes((prev) =>
        prev.map((note) =>
          note.folderId && folderIds.has(note.folderId)
            ? { ...note, folderId: null }
            : note,
        ),
      )
      if (selectedFolderId && folderIds.has(selectedFolderId)) {
        setSelectedFolderId(null)
      }
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Failed to delete folder.'
      setError(message)
    } finally {
      setSaving(false)
    }
  }

  const handleRemoveNote = async (id: string) => {
    if (!token) {
      return
    }
    setError('')
    setSaving(true)

    try {
      await deleteNote(token, id)
      setNotes((prev) => prev.filter((note) => note.id !== id))
      delete noteVersionRef.current[id]
      if (selectedNoteId === id) {
        const remaining = visibleNotes.filter((note) => note.id !== id)
        setSelectedNoteId(remaining[0]?.id ?? null)
      }
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Failed to delete note.'
      setError(message)
    } finally {
      setSaving(false)
    }
  }

  const scheduleSave = (note: Note) => {
    if (!token) {
      return
    }

    if (saveTimeoutRef.current) {
      window.clearTimeout(saveTimeoutRef.current)
    }

    const scheduledVersion = noteVersionRef.current[note.id] ?? 0

    saveTimeoutRef.current = window.setTimeout(async () => {
      setSaving(true)
      try {
        const updated = await updateNote(token, note.id, {
          title: note.title,
          content: note.content,
          folderId: note.folderId,
          tagIds: note.tagIds,
        })
        if ((noteVersionRef.current[note.id] ?? 0) === scheduledVersion) {
          setNotes((prev) =>
            prev.map((item) => (item.id === updated.id ? updated : item)),
          )
        }
      } catch (err) {
        const message =
          typeof err === 'object' && err && 'message' in err
            ? String(err.message)
            : 'Failed to save note.'
        setError(message)
      } finally {
        setSaving(false)
      }
    }, 700)
  }

  const handleUpdateNote = (patch: Partial<Note>) => {
    if (!selectedNoteId) {
      return
    }

    let updatedNote: Note | null = null
    setNotes((prev) =>
      prev.map((note) => {
        if (note.id !== selectedNoteId) {
          return note
        }
        noteVersionRef.current[note.id] = (noteVersionRef.current[note.id] ?? 0) + 1
        updatedNote = {
          ...note,
          ...patch,
          updatedAt: new Date().toISOString(),
        }
        return updatedNote
      }),
    )

    if (updatedNote) {
      scheduleSave(updatedNote)
    }
  }

  const handleToggleTag = (tagId: string) => {
    if (!selectedNoteId) {
      return
    }

    let updatedNote: Note | null = null
    setNotes((prev) =>
      prev.map((note) => {
        if (note.id !== selectedNoteId) {
          return note
        }
        noteVersionRef.current[note.id] = (noteVersionRef.current[note.id] ?? 0) + 1
        const hasTag = note.tagIds.includes(tagId)
        const nextTags = hasTag
          ? note.tagIds.filter((id) => id !== tagId)
          : [...note.tagIds, tagId]
        updatedNote = {
          ...note,
          tagIds: nextTags,
          updatedAt: new Date().toISOString(),
        }
        return updatedNote
      }),
    )

    if (updatedNote) {
      scheduleSave(updatedNote)
    }
  }

  const handleAddTag = async (name: string) => {
    const normalized = name.trim()
    if (!normalized || !token) {
      return
    }
    if (tags.some((tag) => tag.name.toLowerCase() === normalized.toLowerCase())) {
      return
    }

    setError('')

    try {
      const tag = await createTag(token, normalized)
      setTags((prev) => [...prev, tag])
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Failed to create tag.'
      setError(message)
    }
  }

  const handleRemoveTag = async (id: string) => {
    if (!token) {
      return
    }

    setError('')
    try {
      await deleteTag(token, id)
      setTags((prev) => prev.filter((tag) => tag.id !== id))
      setNotes((prev) =>
        prev.map((note) => ({
          ...note,
          tagIds: note.tagIds.filter((tagId) => tagId !== id),
        })),
      )
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Failed to delete tag.'
      setError(message)
    }
  }

  if (!token) {
    return <AuthPanel onAuthSuccess={handleAuthSuccess} />
  }

  return (
    <div className="app">
      <header className="app-header">
        <div className="brand">
          <div className="brand-title">
            <span>NetNotes</span>
            <span className="brand-sub">Notes</span>
          </div>
          {(loading || saving) && (
            <span className="status-pill">{loading ? 'Syncing' : 'Saving'}</span>
          )}
        </div>
        <div className="header-actions">
          {email && <span className="user-pill">{email}</span>}
          <button type="button" className="ghost" onClick={handleLogout}>
            Log out
          </button>
        </div>
      </header>

      {error && <div className="error-banner">{error}</div>}

      <main className="app-grid">
        <section className="panel">
          <div className="panel-header">
            <h2>Folders</h2>
          </div>
          <div className="panel-content">
            <div className="inline-form folder-form">
              <input
                type="text"
                placeholder={selectedFolderId ? 'New subfolder' : 'New root folder'}
                value={newFolderName}
                onChange={(event) => setNewFolderName(event.target.value)}
              />
              <button type="button" onClick={handleAddFolder}>
                Add
              </button>
            </div>
            <FolderTree
              folders={folders}
              selectedId={selectedFolderId}
              onSelect={setSelectedFolderId}
              onRemove={handleRemoveFolder}
            />
          </div>
        </section>

        <section className="panel">
          <NoteList
            notes={visibleNotes}
            selectedId={selectedNoteId}
            onSelect={setSelectedNoteId}
            onAdd={handleAddNote}
            onRemove={handleRemoveNote}
          />
        </section>

        <section className="panel editor-panel">
          <div className="panel-content">
            <MarkdownEditor
              note={selectedNote}
              tags={tags}
              onChange={handleUpdateNote}
              onToggleTag={handleToggleTag}
            />
            <TagManager tags={tags} onAdd={handleAddTag} onRemove={handleRemoveTag} />
          </div>
        </section>
      </main>
    </div>
  )
}

export default App
