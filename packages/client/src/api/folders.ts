import { apiFetch } from './client'
import type { Folder } from '../types'

export type FolderResponse = {
  id: string
  parentFolderId: string | null
  name: string
  createdAt: string
  updatedAt: string
}

const toFolder = (folder: FolderResponse): Folder => ({
  id: folder.id,
  name: folder.name,
  parentId: folder.parentFolderId,
})

export const listFolders = async (token: string) => {
  const folders = await apiFetch<FolderResponse[]>('/api/folders', { token })
  return folders.map(toFolder)
}

export const createFolder = async (
  token: string,
  payload: { name: string; parentFolderId: string | null },
) => {
  const folder = await apiFetch<FolderResponse>('/api/folders', {
    method: 'POST',
    token,
    body: JSON.stringify(payload),
  })
  return toFolder(folder)
}

export const updateFolder = async (
  token: string,
  id: string,
  payload: { name: string; parentFolderId: string | null },
) => {
  const folder = await apiFetch<FolderResponse>(`/api/folders/${id}`, {
    method: 'PUT',
    token,
    body: JSON.stringify(payload),
  })
  return toFolder(folder)
}

export const deleteFolder = async (token: string, id: string) =>
  apiFetch<void>(`/api/folders/${id}`, { method: 'DELETE', token })
