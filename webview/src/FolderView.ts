import 'virtual-table-component'
import { SortOptions, VirtualTable } from 'virtual-table-component'
import { HistoryOption, ItemsResult, ProcessResult, RequestItem, SortParams, getJsonRequest } from './requests'
import { Columns } from './Columns'
import { Item, ItemMapItem } from './item'
import { FileChanges } from './FileChanges'
import { delayAsync } from 'functional-extensions'
import { CMD, CMD_REFRESH, CMD_RELOAD, CMD_SELECTALL, CMD_SELECTALLABOVE, CMD_SELECTALLBENEATH, CMD_SELECTNONE, Events, FOCUSINPUT, PATHCHANGED } from './Events'

export class FolderView {
    constructor(id: string) {
        this.tableView = document.getElementById(id) as VirtualTable<Item>
        this.tableView.setStylesheet("css/tableview.css")
        this.tableView.setOnColumnWidthChange(cols => this.onColumnWidthChange(cols))
        this.tableView.setOnSort(e => this.onSort(e))
        this.restriction = document.getElementById(`restriction-${id}`) as HTMLInputElement
        this.pathInput = document.getElementById(`pathinput-${id}`) as HTMLInputElement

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
            for (let i = 0; i < this.columnCount - 1; i++) {
                const element = tr.querySelector(`#item${i}`) as HTMLElement
                if (i == 0 && item?.exifValue?.date)
                    element.textContent = item?.exifValue?.date
                else if (item.values.length > i) {
                    element.textContent = item.values[i]
                }
            }
        })

        this.tableView.addEventListener("position-changed", async evt => {
            await this.jsonRequest<RequestItem, ProcessResult>("onposition", { name: this.getItem(evt.detail.pos) })
        })

        this.tableView.addEventListener("process-selected", async evt => {
            const res = await this.jsonRequest<RequestItem, ProcessResult>("process", { name: this.getItem(evt.detail.pos) })
            if (res.itemsResult) {
                this.stopRestriction()
                this.checkColumns(res.itemsResult.columns)
                this.setItems(res.itemsResult.items)
                this.tableView.setPosition(res.itemsResult.pos)
            }
        })

        this.tableView.addEventListener("focusin", async () => 
            await this.jsonRequest<{}, {}>("onfocus", {})
        )

        this.tableView.addEventListener("keydown", async evt => {
            if (evt.key == "Escape") 
                this.stopRestriction()
            else if (evt.key == "Backspace") {
                if (!this.unrestrictedItems) {
                    const itemsResult = await this.jsonRequest<HistoryOption, ItemsResult>(`history`, { forward: evt.shiftKey })
                    this.checkColumns(itemsResult.columns)
                    this.setItems(itemsResult.items)
                }
                else {
                    this.restriction.value = this.restriction.value.slice(0, -1)
                    if (!this.restriction.value)
                        this.stopRestriction()
                    else {
                        const restricted = this.unrestrictedItems.filter(n => n.text.toLowerCase().startsWith(this.restriction.value))
                        this.tableView.setItems(restricted)
                    }
                }
            }
            else if (evt.key.length == 1) {
                if (!this.unrestrictedItems) {
                    const items = this.tableView.getItems()
                    const restricted = items.filter(n => n.text.toLowerCase().startsWith(evt.key))
                    if (restricted.length > 0) {
                        this.unrestrictedItems = items
                        this.tableView.setItems(restricted)
                        this.restriction.classList.add("show")
                        this.restriction.value += evt.key
                    }
                } else {
                    const restricted = this.unrestrictedItems.filter(n => n.text.toLowerCase().startsWith(this.restriction.value + evt.key))
                    if (restricted.length > 0) {
                        this.tableView.setItems(restricted)
                        this.restriction.value += evt.key
                    }
                }
            }
        }) 

        this.tableView.addEventListener("mousedown", evt => {
            if (evt.ctrlKey) {
                evt.preventDefault()
                evt.stopPropagation()
                const items = this.tableView.getItems()
                const pos = this.tableView.getPosition()
                const selItem = items[pos]
                if (selItem.isSelectable)
                    selItem.selected = !selItem.selected
                this.tableView.refresh()
            }
        })

        this.pathInput.addEventListener("keydown", async evt => {
            if (evt.key == "Tab") {
                evt.preventDefault()
                evt.stopPropagation()
                this.tableView.focus()
            }
            else if (evt.key == "Enter") {
                console.log("enter", this.pathInput.value)
                const res = await this.jsonRequest<RequestItem, ProcessResult>("process", { name: this.pathInput.value })
                if (res.itemsResult) {
                    this.stopRestriction()
                    this.checkColumns(res.itemsResult.columns)
                    this.setItems(res.itemsResult.items)
                    this.tableView.setPosition(res.itemsResult.pos)
                    this.tableView.focus()
                }
            }
        })

        this.pathInput.addEventListener("focus", () => setTimeout(() => this.pathInput.select()))

        this.initializeEvents(id);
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
        const itemsResult = await this.jsonRequest<{}, ItemsResult>("init", {})
        this.checkColumns(itemsResult.columns)
        this.setItems(itemsResult.items)
        this.tableView.setPosition(itemsResult.pos)
    }

    private async setItems(items: Item[]) {
        this.tableView.setItems(items)
        this.itemsMap = this.createItemsMap(items)
        this.changeDetectionCancellation = true
        this.detectChanges()
    }

    private createItemsMap(items: Item[]) {
        return new Map(items.map((item, idx) => [item.text, { item, idx }]))
    }

    private async onSort(e: SortOptions) {
        this.stopRestriction()
        var selection = this.getItem(this.tableView.getPosition())
        const res = await this.jsonRequest<SortParams, ProcessResult>("sort", {
            column: e.index,
            descending: e.descending,
            subcolumn: e.subColumn
        })
        if (res.itemsResult) {
            this.setItems(res.itemsResult.items)
            const pos = this.itemsMap.get(selection)?.idx || 0
            this.tableView.setPosition(pos)
        }
    }

    private async detectChanges() {
        this.changeDetectionCancellation = false
        while (!this.changeDetectionCancellation) {
            const res = await this.jsonRequest<{}, FileChanges>("getFileChanges", {})
            console.log("Changes", res)
            if (res.changes == undefined)
                break

            res.changes.forEach(n => {
                if (n.item) {
                    const item = this.itemsMap.get(n.item.text)?.item
                    if (item && n.item.exifValue)
                        item.exifValue = n.item.exifValue
                    if (item && n.item.values.length == 3)
                        item.values = n.item.values
                } else if (n.deleted) {
                    if (!this.unrestrictedItems) {
                        let items = this.tableView.getItems()
                        items = items.filter((_, i) => i != n.deleted?.position)
                        this.tableView.setItems(items, true)
                        this.itemsMap = this.createItemsMap(items)
                        this.tableView.setPosition(n.deleted.selection)
                    } else {
                        this.unrestrictedItems = this.unrestrictedItems.filter((_, i) => i != n.deleted?.position)
                        this.itemsMap = this.createItemsMap(this.unrestrictedItems)
                    }
                } else if (n.created) {
                    if (!this.unrestrictedItems) {
                        let items = this.tableView.getItems()
                        items = [...items.slice(0, n.created.position), n.created.item, ...items.slice(n.created.position)]
                        this.tableView.setItems(items, true)
                        this.itemsMap = this.createItemsMap(items)
                        this.tableView.setPosition(n.created.selection)
                    } else {
                        this.unrestrictedItems = [
                            ...this.unrestrictedItems.slice(0, n.created.position), n.created.item, ...this.unrestrictedItems.slice(n.created.position)
                        ]
                        this.itemsMap = this.createItemsMap(this.unrestrictedItems)
                    }
                } else if (n.renamed) {
                    if (!this.unrestrictedItems) {
                        let items = this.tableView.getItems()
                        items = items.filter((_, i) => i != n.renamed?.oldPosition)
                        items = [...items.slice(0, n.renamed.position), n.renamed.item, ...items.slice(n.renamed.position)]
                        this.tableView.setItems(items, true)
                        this.itemsMap = this.createItemsMap(items)
                        this.tableView.setPosition(n.renamed.selection)
                    } else {
                        this.unrestrictedItems = this.unrestrictedItems.filter((_, i) => i != n.renamed?.oldPosition)
                        this.unrestrictedItems = [
                            ...this.unrestrictedItems.slice(0, n.renamed.position), n.renamed.item, ...this.unrestrictedItems.slice(n.renamed.position)]
                        this.itemsMap = this.createItemsMap(this.unrestrictedItems)
                    }
                }
            })
            this.tableView.refresh()
            await delayAsync(40)
        }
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

    private getItem(pos: number) {
        return this.tableView.getItems()[pos].text;
    }

    private stopRestriction() {
        if (this.unrestrictedItems) {
            this.restriction.value = ""
            const pos = this.tableView.getPosition()
            const text = this.tableView.getItems()[pos].text
            const lastPos = Math.max(this.unrestrictedItems.findIndex(n => n.text == text), 0)
            this.tableView.setItems(this.unrestrictedItems, true)
            this.tableView.setPosition(lastPos)
            this.unrestrictedItems = undefined
            this.restriction.classList.remove("show")
        }
    }

    private initializeEvents(id: string) {
        const ws = new WebSocket(`ws://localhost:8080/events-${id}`)
        ws.onmessage = evt => {
            const event = JSON.parse(evt.data) as Events
            switch (event.msg) {
                case FOCUSINPUT:
                    this.pathInput.focus()
                    break
                case PATHCHANGED:
                    this.pathInput.value = event.path || ""
                    break
                case CMD:
                    this.onCmd(event.cmd!)
                    break
            }
        }
    }

    private async onCmd(cmd: string) {
        switch (cmd) {
            case CMD_SELECTALL:
                {
                    const items = this.tableView.getItems()
                    items.forEach(n => {
                        if (n.isSelectable)
                            n.selected = true
                    })
                    this.tableView.refresh()
                }
                break
            case CMD_SELECTNONE:
                {
                    const items = this.tableView.getItems()
                    items.forEach(n => {
                        if (n.isSelectable)
                            n.selected = false
                    })
                    this.tableView.refresh()
                }
                break
            case CMD_SELECTALLABOVE:
                {
                    const items = this.tableView.getItems()
                    const pos = this.tableView.getPosition()
                    items.forEach((n, i) => {
                        if (n.isSelectable)
                            n.selected = i <= pos
                    })
                    this.tableView.refresh()
                }
                break
            case CMD_SELECTALLBENEATH:
                {
                    const items = this.tableView.getItems()
                    const pos = this.tableView.getPosition()
                    items.forEach((n, i) => {
                        if (n.isSelectable)
                            n.selected = i >= pos
                    })
                    this.tableView.refresh()
                }
                break
            case CMD_RELOAD:
                {
                    var selection = this.getItem(this.tableView.getPosition())
                    const res = await this.jsonRequest<{}, ProcessResult>("reload", {})
                    if (res.itemsResult) {
                        this.stopRestriction()
                        this.setItems(res.itemsResult.items)
                        const pos = this.itemsMap.get(selection)?.idx || 0
                        this.tableView.setPosition(pos)
                    }
                }
                break
            case CMD_REFRESH:
                {
                    var selection = this.getItem(this.tableView.getPosition())
                    const res = await this.jsonRequest<{}, ProcessResult>("refresh", {})
                    if (res.itemsResult) {
                        this.stopRestriction()
                        this.setItems(res.itemsResult.items)
                        const pos = this.itemsMap.get(selection)?.idx || 0
                        this.tableView.setPosition(pos)
                    }
                }
                break
        }
    }

    private tableView: VirtualTable<Item>
    private restriction: HTMLInputElement
    private pathInput: HTMLInputElement
    private colId: string = ""
    private itemsMap: Map<string, ItemMapItem> = new Map<string, ItemMapItem>()
    private columnCount = 0
    private jsonRequest: <TIn, TOut>(cmd: string, msg: TIn) => Promise<TOut>
    private changeDetectionCancellation = false
    private unrestrictedItems: Item[] | undefined
}