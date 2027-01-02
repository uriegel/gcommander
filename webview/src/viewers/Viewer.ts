export class Viewer extends HTMLElement {
    constructor() {
        super()
    }

    connectedCallback() {
        this.shadow = this.attachShadow({ mode: "open" })
        const template = document.getElementById("viewer-template")! as HTMLTemplateElement
        console.log("template", template)
        this.shadow.appendChild(template.content.cloneNode(true))
        this.img = this.shadow.getElementById("img")! as HTMLImageElement
        console.log("this.img", this.img)
    }

     get path() {
        return this._path
    }

    set path(val: string) {
        this._path = val
        if (val.endsWith(".jpg"))
            this.img.src = `http://localhost:8080/file${val}`
    }

    private shadow!: ShadowRoot
    private img!: HTMLImageElement
    private _path = ""
}
customElements.define('preview-viewer', Viewer)