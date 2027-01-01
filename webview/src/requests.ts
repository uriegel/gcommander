import { Columns } from "./Columns"
import { Item } from "./item"

export const getJsonRequest = <TIn, TOut>(id: string) => {
    const jsonRequest = async <TIn, TOut>(cmd: string, msg: TIn) => {
        const payload = {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(msg)
        }
        const response = await fetch(`http://localhost:8080/requests/${id}/${cmd}`, payload)
        const res = await response.json() as TOut
        return res
    }
    return jsonRequest
}

export interface ItemsResult {
    columns: Columns
    items: Item[]
    pos: number
}

export interface ProcessResult {
    itemsResult?: ItemsResult
}

export interface RequestItem {
    name: string 
}

export interface HistoryOption {
    forward: boolean 
}

export interface SortParams {
    column: number
    descending: boolean
    subcolumn?: boolean
}
