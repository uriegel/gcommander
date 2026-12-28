import 'virtual-table-component'
import { VirtualTable } from 'virtual-table-component'
import { ItemsResult, getJsonRequest } from './requests'

type Item = {
    index: number    
    name: string
    date: string
}

export class FolderView {
    constructor(id: string) {
        this.tableView = document.getElementById(id) as VirtualTable<Item>
        this.tableView.setColumns([
            { text: "Name", sortable: true, subColumn: "Type" },
            { text: "Date" },
            { text: "Size", isRightAligned: true, sortable: true },
        ])
        this.tableView.addEventListener("create-rowitem", evt => {
            const template = document.getElementById('item') as HTMLTemplateElement
            const tr = (template.content.cloneNode(true) as HTMLElement).firstElementChild as HTMLTableRowElement
            evt.detail.tr = tr
        })
        this.tableView.addEventListener("measure-rowitem", evt => {
            const tr = evt.detail.tr
            const img = tr.querySelector('#img')
            const sp = tr.querySelector('#text') as HTMLSpanElement
            sp.textContent = 'Measuring...'
        })
        this.tableView.addEventListener("render-rowitem", evt => {
            const item = evt.detail.item as Item
            const tr = evt.detail.tr as HTMLTableRowElement
            if (item.index == 10)
                tr.classList.add("hidden")
            else
                tr.classList.remove("hidden")
            const number = item.name.slice(-1)
            const img = tr.querySelector('#img') as HTMLImageElement
            img.src = `image/icon${number}`
            const sp = tr.querySelector('#text') as HTMLSpanElement
            sp.textContent = item.name
            const element2 = tr.querySelector('#item2') as HTMLSpanElement
            element2.textContent = item.date
            const element3 = tr.querySelector('#item3') as HTMLSpanElement
            element3.textContent = `${item.index}`
        })
        setTimeout(() => {
            this.tableView.setItems(Array.from({ length: 70_000 }, (value, index) => ({
                name: `Item with index: ${index}`,
                date: "12/7/2026 14:18",
                index: index
            })))
        })
        this.jsonRequest = getJsonRequest(id)

        this.init()
    }

    async init() {
        // chrome.webview.addEventListener('message', event => onEvent(event.data))
        const itemsResult = await this.jsonRequest<{}, ItemsResult>("init", {})
        //checkColumns(itemsResult.columns)
        //setItems(itemsResult.items)
        this.tableView.setPosition(itemsResult.pos)
    }

    private tableView: VirtualTable<Item>
    private jsonRequest: <TIn, TOut>(cmd: string, msg: TIn) => Promise<TOut>

}