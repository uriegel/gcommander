record Events
(
    string Msg,
    string? Path = null
)
{
    public static Events FocusInput() => new("focusinput");
    public static Events PathChanged(string path) => new("pathchanged", Path: path);
};
