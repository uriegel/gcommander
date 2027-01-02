record Events
(
    string Msg,
    string? Path = null,
    string? Cmd = null,
    bool? Show = null
)
{
    public static Events FocusInput() => new("focusinput");
    public static Events PathChanged(string path) => new("pathchanged", Path: path);
    public static Events SendCommand(string cmd) => new("cmd", Cmd: cmd);
    public static Events SendPreview(bool show) => new("preview", Show: show);
    public static Events SendSelectedPath(string path) => new("selectedpath", Path: path);
};
