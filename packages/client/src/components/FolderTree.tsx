import type { Folder } from '../types'

const getChildren = (folders: Folder[], parentId: string | null) =>
  folders.filter((folder) => folder.parentId === parentId)

type FolderTreeProps = {
  folders: Folder[]
  selectedId: string | null
  onSelect: (id: string | null) => void
  onRemove: (id: string) => void
}

export const FolderTree = ({ folders, selectedId, onSelect, onRemove }: FolderTreeProps) => {
  const renderBranch = (parentId: string | null, depth = 0) => {
    const children = getChildren(folders, parentId)
    if (children.length === 0) {
      return null
    }

    return (
      <ul className="folder-tree" style={{ paddingLeft: depth * 12 }}>
        {children.map((folder) => (
          <li key={folder.id}>
            <div className="folder-row">
              <button
                type="button"
                className={`folder-item ${selectedId === folder.id ? 'active' : ''}`}
                onClick={() => onSelect(folder.id)}
              >
                {folder.name}
              </button>
              <button
                type="button"
                className="icon-button danger"
                onClick={(event) => {
                  event.stopPropagation()
                  onRemove(folder.id)
                }}
              >
                Delete
              </button>
            </div>
            {renderBranch(folder.id, depth + 1)}
          </li>
        ))}
      </ul>
    )
  }

  return (
    <div>
      <button
        type="button"
        className={`folder-item root ${selectedId === null ? 'active' : ''}`}
        onClick={() => onSelect(null)}
      >
        All Notes
      </button>
      {renderBranch(null)}
    </div>
  )
}
