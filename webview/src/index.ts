import 'grid-splitter'
import './viewers/Viewer'
import { FolderView } from './FolderView.js'
import { Events, PREVIEW, SELECTEDPATH } from './Events.js'
import { GridSplitter } from 'grid-splitter'
import { Viewer } from './viewers/Viewer'

const folderLeft = new FolderView("table-left")
const folderRight = new FolderView("table-right")
const previewSplitter = document.getElementById('preview-splitter')! as GridSplitter
const viewer = document.getElementById('viewer')! as Viewer
folderLeft.focus()
document.addEventListener("keydown", evt => onKeyDown(evt))
initializeEvents()

function onKeyDown(evt: KeyboardEvent) {
    if (evt.key == "Tab") {
        evt.preventDefault()
        evt.stopPropagation()
        if (folderLeft.isFocused())
            folderRight.focus()
        else
            folderLeft.focus()
    }
}

function initializeEvents() {
    const ws = new WebSocket(`ws://localhost:8080/mainevents`)
    ws.onmessage = evt => {
        const event = JSON.parse(evt.data) as Events
        switch (event.msg) {
            case PREVIEW:
                previewSplitter.secondInvisible = event.show != true
                break
            case SELECTEDPATH:
                viewer.path = event.path ?? ""
                break
        }
    }
}
