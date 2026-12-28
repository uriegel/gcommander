import { Column } from "virtual-table-component"

export interface Columns {
    id: string
    allowDrop?: boolean
    values: Column[]
}

