import 'grid-splitter'
import { FolderView } from './FolderView.js'

const folderLeft = new FolderView("table-left")
const folderRight = new FolderView("table-right")
folderLeft.focus()
document.addEventListener("keydown", evt => onKeyDown(evt))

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