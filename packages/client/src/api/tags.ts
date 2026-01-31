import { apiFetch } from './client'
import type { Tag } from '../types'

export type TagResponse = {
  id: string
  name: string
  createdAt: string
  updatedAt: string
}

const toTag = (tag: TagResponse): Tag => ({
  id: tag.id,
  name: tag.name,
})

export const listTags = async (token: string) => {
  const tags = await apiFetch<TagResponse[]>('/api/tags', { token })
  return tags.map(toTag)
}

export const createTag = async (token: string, name: string) => {
  const tag = await apiFetch<TagResponse>('/api/tags', {
    method: 'POST',
    token,
    body: JSON.stringify({ name }),
  })
  return toTag(tag)
}

export const updateTag = async (token: string, id: string, name: string) => {
  const tag = await apiFetch<TagResponse>(`/api/tags/${id}`, {
    method: 'PUT',
    token,
    body: JSON.stringify({ name }),
  })
  return toTag(tag)
}

export const deleteTag = async (token: string, id: string) =>
  apiFetch<void>(`/api/tags/${id}`, { method: 'DELETE', token })
