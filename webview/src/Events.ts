export type Events = {
    msg: string
    path?: string
    cmd?: string
    show?: boolean
}

export const FOCUSINPUT = "focusinput"
export const PATHCHANGED = "pathchanged"
export const CMD = "cmd"
export const PREVIEW = "preview"
export const SELECTEDPATH = "selectedpath"

export const CMD_SELECTALL = "selectall"
export const CMD_SELECTNONE = "selectnone"
export const CMD_SELECTALLABOVE = "selectallabove"
export const CMD_SELECTALLBENEATH = "selectallbeneath"
export const CMD_RELOAD = "reload"
export const CMD_REFRESH = "refresh"

