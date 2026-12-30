import 'virtual-table-component'
import { VirtualTable } from 'virtual-table-component'
import { ItemsResult, ProcessResult, getJsonRequest } from './requests'
import { Columns } from './Columns'
import { Item } from './item'

export class FolderView {
    constructor(id: string) {
        this.tableView = document.getElementById(id) as VirtualTable<Item>
        this.tableView.setStylesheet("css/tableview.css")
        this.tableView.setOnColumnWidthChange(cols => this.onColumnWidthChange(cols))

        this.tableView.addEventListener("create-rowitem", evt => {
            const template = document.getElementById('item') as HTMLTemplateElement
            const tr = (template.content.cloneNode(true) as HTMLElement).firstElementChild as HTMLTableRowElement
            for (let i = 0; i < this.columnCount - 1; i++) {
                const td = document.createElement("td")
                td.id = `item${i}`
                tr.appendChild(td)
            }
            evt.detail.tr = tr
        })
        this.tableView.addEventListener("measure-rowitem", evt => {
            const tr = evt.detail.tr
            const sp = tr.querySelector('#text') as HTMLSpanElement
            sp.textContent = 'Measuring...'
        })
        this.tableView.addEventListener("render-rowitem", evt => {
            const tr = evt.detail.tr
            const item = evt.detail.item as Item
            if (item.hidden)
                tr.classList.add("isHidden")
            else
                tr.classList.remove("isHidden")
            if (item?.exifValue?.date)
                tr.classList.add("exif")
            else
                tr.classList.remove("exif")
            if (item.selected)
                tr.classList.add("selected")
            else
                tr.classList.remove("selected")
            const img = tr.querySelector('#img') as HTMLImageElement
            img.src = item.icon
            const sp = tr.querySelector('#text') as HTMLSpanElement
            sp.textContent = item.text
            for (let i = 0; i < this.columnCount; i++) {
                const element = tr.querySelector(`#item${i}`) as HTMLElement
                if (i == 0 && item?.exifValue?.date) 
                    element.textContent = item?.exifValue?.date
                else if (item.values.length > i)
                    element.textContent = item.values[i]
            }
        })

        this.tableView.addEventListener("position-changed", async evt => {
            await this.jsonRequest<{}, ProcessResult>(`onposition/${this.getPosition(evt.detail.pos)}`, {})
        })

        this.tableView.addEventListener("process-selected", async evt => {
            const res = await this.jsonRequest<{}, ProcessResult>(`process/${this.getPosition(evt.detail.pos)}`, {})
            if (res.itemsResult) {
                // stopRestriction()
                this.checkColumns(res.itemsResult.columns)
                this.setItems(res.itemsResult.items)
                this.tableView.setPosition(res.itemsResult.pos)
            }
        })

        this.tableView.addEventListener("focusin", async () => 
            await this.jsonRequest<{}, {}>("onfocus", {})
        )

        this.jsonRequest = getJsonRequest(id)

        this.init()
    }

    async focus() {
        this.tableView.focus()
        await this.jsonRequest<{}, {}>("onfocus", {})
    }

    isFocused() {
        return this.tableView.contains(document.activeElement)
    }

    private async init() {
        // chrome.webview.addEventListener('message', event => onEvent(event.data))
        const itemsResult = await this.jsonRequest<{}, ItemsResult>("init", {})
        this.checkColumns(itemsResult.columns)
        this.setItems(itemsResult.items)
        this.tableView.setPosition(itemsResult.pos)
    }

    private async setItems(items: Item[]) {
        this.tableView.setItems(items)
        // itemsMap = createItemsMap(items)
        // changeDetectionCancellation = true
        // detectChanges()
    }

    private checkColumns(columns: Columns) {
        if (columns) {
            this.colId = columns.id
            this.columnCount = columns.values.length
            this.tableView.setColumns(columns.values)
            const widthsStr = localStorage.getItem(`columnWidths-${this.colId}`)
            if (widthsStr)
                this.tableView.setColumnWidths(JSON.parse(widthsStr))
        }
    }

    private onColumnWidthChange(cols: number[]) {
        localStorage.setItem(`columnWidths-${this.colId}`, JSON.stringify(cols))
    }

    private getPosition(pos?: number) {
    if (!pos)
        pos = this.tableView.getPosition()
//    if (!this.unrestrictedItems)
        return pos;
    // else {
    //     const text = this.tableView.getItems()[pos].text
    //     return this.unrestrictedItems.findIndex(n => n.text == text)
    // }
}

    private tableView: VirtualTable<Item>
    private colId: string = ""
    private columnCount = 0
    private jsonRequest: <TIn, TOut>(cmd: string, msg: TIn) => Promise<TOut>
}