import { apiFetch } from './client'
import type { Note } from '../types'

export type TagSummary = {
  id: string
  name: string
}

export type NoteResponse = {
  id: string
  folderId: string | null
  title: string
  content: string
  contentHtml: string
  createdAt: string
  updatedAt: string
  tags: TagSummary[]
}

const toNote = (note: NoteResponse): Note => ({
  id: note.id,
  title: note.title,
  content: note.content,
  contentHtml: note.contentHtml,
  folderId: note.folderId,
  tagIds: note.tags.map((tag) => tag.id),
  createdAt: note.createdAt,
  updatedAt: note.updatedAt,
})

export const listNotes = async (token: string, folderId?: string | null) => {
  const query = folderId ? `?folderId=${encodeURIComponent(folderId)}` : ''
  const notes = await apiFetch<NoteResponse[]>(`/api/notes${query}`, { token })
  return notes.map(toNote)
}

export const createNote = async (
  token: string,
  payload: { title: string; content: string; folderId: string | null; tagIds: string[] },
) => {
  const note = await apiFetch<NoteResponse>('/api/notes', {
    method: 'POST',
    token,
    body: JSON.stringify(payload),
  })
  return toNote(note)
}

export const updateNote = async (
  token: string,
  id: string,
  payload: { title: string; content: string; folderId: string | null; tagIds: string[] },
) => {
  const note = await apiFetch<NoteResponse>(`/api/notes/${id}`, {
    method: 'PUT',
    token,
    body: JSON.stringify(payload),
  })
  return toNote(note)
}

export const deleteNote = async (token: string, id: string) =>
  apiFetch<void>(`/api/notes/${id}`, { method: 'DELETE', token })
