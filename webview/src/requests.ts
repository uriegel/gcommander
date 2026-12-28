import { Columns } from "./Columns"
import { Item } from "./item"

export const jsonRequest = async <TIn, TOut>(cmd: string, msg: TIn) => {
    const payload = {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(msg)
    }
    const response = await fetch(`http://localhost:8080/requests/${cmd}`, payload)
    const res = await response.json() as TOut
    return res 
}

export interface ItemsResult {
    columns: Columns
    items: Item[]
    pos: number
}
