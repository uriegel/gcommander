record Events
(
    string Msg,
    string? Path = null,
    string? Cmd = null
)
{
    public static Events FocusInput() => new("focusinput");
    public static Events PathChanged(string path) => new("pathchanged", Path: path);
    public static Events SendCommand(string cmd) => new("cmd", Cmd: cmd);
};
