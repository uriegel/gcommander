export interface Item {
    text: string
    icon: string
    values: string[]
    isSelectable?: boolean
    selected?: boolean
    hidden?: boolean
    exifValue?: ExifValue
}

interface ExifValue {
    date: string   
}

export interface ItemMapItem {
    item: Item
    idx: number
}