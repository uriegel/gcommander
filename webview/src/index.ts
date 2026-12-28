import 'grid-splitter'
import 'virtual-table-component'
import { VirtualTable } from 'virtual-table-component'

type Item = {
    index: number    
    name: string
    date: string
}

const tableView = document.getElementById("table-left") as VirtualTable<Item>
tableView.setColumns([
    { text: "Name", sortable: true, subColumn: "Type" }, 
    { text: "Date" }, 
    { text: "Size", isRightAligned: true, sortable: true }, 
])
tableView.addEventListener("create-rowitem", evt => {
    const template = document.getElementById('item') as HTMLTemplateElement
    const tr = (template.content.cloneNode(true) as HTMLElement).firstElementChild as HTMLTableRowElement
    evt.detail.tr = tr
})
tableView.addEventListener("measure-rowitem", evt => {
    const tr = evt.detail.tr
    const img = tr.querySelector('#img')
    const sp = tr.querySelector('#text') as HTMLSpanElement
    sp.textContent = 'Measuring...'
})
tableView.addEventListener("render-rowitem", evt => {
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
    tableView.setItems(Array.from({ length: 70_000 }, (value, index) => ({
        name: `Item with index: ${index}`,
        date: "12/7/2026 14:18",
        index: index
    })))
})

const tableViewRight = document.getElementById("table-right") as VirtualTable
tableViewRight.setColumns([
    { text: "Name", sortable: true, subColumn: "Type" }, 
    { text: "Date" }, 
    { text: "Size", isRightAligned: true, sortable: true }, 
])
tableViewRight.setColumns([
    { text: "Name", sortable: true, subColumn: "Type" }, 
    { text: "Date" }, 
    { text: "Size", isRightAligned: true, sortable: true }, 
])
tableViewRight.addEventListener("create-rowitem", evt => {
    const template = document.getElementById('item') as HTMLTemplateElement
    const tr = (template.content.cloneNode(true) as HTMLElement).firstElementChild as HTMLTableRowElement
    evt.detail.tr = tr
})
tableViewRight.addEventListener("measure-rowitem", evt => {
    const tr = evt.detail.tr
    const img = tr.querySelector('#img')
    const sp = tr.querySelector('#text') as HTMLSpanElement
    sp.textContent = 'Measuring...'
})
tableViewRight.addEventListener("render-rowitem", evt => {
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
    tableViewRight.setItems(Array.from({ length: 20 }, (value, index) => ({
        name: `Item with index: ${index}`,
        date: "12/7/2026 14:18",
        index: index
    })))
}) //, 10000)
