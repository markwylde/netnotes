export type Folder = {
  id: string
  name: string
  parentId: string | null
}

export type Tag = {
  id: string
  name: string
}

export type Note = {
  id: string
  title: string
  content: string
  contentHtml: string
  folderId: string | null
  tagIds: string[]
  createdAt: string
  updatedAt: string
}
