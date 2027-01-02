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
        this.media = this.shadow.getElementById("media")! as HTMLVideoElement
        console.log("this.img", this.img)
    }

     get path() {
        return this._path
    }

    set path(val: string) {
        this._path = val
        const probe = val.toLowerCase()
        this.media.pause()
        if (probe.endsWith(".jpg") || probe.endsWith(".png") || probe.endsWith(".jpeg")) {
            this.img.src = `http://localhost:8080/file${val}`
            this.img.classList.toggle("hidden", false)
            this.media.classList.toggle("hidden", true)
        } else if (probe.endsWith(".mp4") || probe.endsWith(".mkv") || probe.endsWith(".mp3")) {
            this.media.src = `http://localhost:8080/file${val}`
            this.media.classList.toggle("hidden", false)
            this.img.classList.toggle("hidden", true)
        } else {
            this.media.classList.toggle("hidden", true)
            this.img.classList.toggle("hidden", true)
        }
    }

    private shadow!: ShadowRoot
    private img!: HTMLImageElement
    private media!: HTMLVideoElement
    private _path = ""
}
customElements.define('preview-viewer', Viewer)