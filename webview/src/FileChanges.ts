import { Item } from "./item"

export interface FileChanges {
    changes: FileChange[]
}

interface FileChange {
    deleted?: Change
    created?: CreatedChange
    renamed?: RenamedChange
    item: Item
}

interface Change {
    position: number
    selection: number
    item: Item
}

interface CreatedChange extends Change {
    item: Item
}

interface RenamedChange extends Change {
    oldPosition: number
}
