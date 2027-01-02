using Gtk4DotNet;

class MainWindow : ApplicationWindow
{
    public MainWindow(WindowBuilder builder) : base(builder)
    {
        StyleContext.AddProviderForDisplay(
            Display.GetDefault(),
            CssProvider.FromResource("style"),
            StyleProviderPriority.Application);

        var w = Application.Settings.GetInt("width");
        var h = Application.Settings.GetInt("height");
        if (w.HasValue && w.Value > 0 && h.HasValue && h.Value > 0)
            SetDefaultSize(w.Value, h.Value);

        using var settings = view.GetSettings();
        settings.EnableDeveloperExtras = true;
        view.DisableContextMenu();
        view.LoadUri("http://localhost:8080/index.html");
        view.GrabFocus();

        DataContext = MainContext.Instance;
        MainContext.Instance.FolderLeft = leftFolder.Context;
        MainContext.Instance.FolderRight = rightFolder.Context;
        MainContext.Instance.ChangeFolderContext(leftFolder.Context);
        statusText.Binding("label", nameof(MainContext.SelectedPath));
        statusText.Binding("visible", nameof(MainContext.StatusChoice), BindingFlags.Default, s => (StatusChoice?)s == StatusChoice.Status);
        labelDirs.Binding("label", nameof(MainContext.CurrentDirectoryCount));
        labelFiles.Binding("label", nameof(MainContext.CurrentFileCount));
        backgroundActionText.SetBinding("label", nameof(MainContext.BackgroundAction), BindingFlags.Default, GetBackgroundAction);
        backgroundActionText.Binding("visible", nameof(MainContext.StatusChoice), BindingFlags.Default, s => (StatusChoice?)s == StatusChoice.BackgroundAction);
        actionBar.SetBindingToCss("info", nameof(MainContext.StatusChoice), s => (StatusChoice?)s == StatusChoice.BackgroundAction);

        AddActions(new SimpleAction("devtools", ShowDevTools, "<Ctrl><Shift>I"));
        AddActions(new SimpleAction("focusinput", () => MainContext.Instance.FolderContext?.FocusInput(), "<Shift>Tab"));
        AddActions(new SimpleAction("selectall", () => MainContext.Instance.FolderContext?.SelectAll(), "KP_Add"));
        AddActions(new SimpleAction("selectnone", () => MainContext.Instance.FolderContext?.SelectNone(), "KP_Subtract"));
        AddActions(new SimpleAction("toggleselection", () => MainContext.Instance.FolderContext?.SelectAll(), "Insert"));
        AddActions(new SimpleAction("sel-all-above", () => MainContext.Instance.FolderContext?.SelectAllAbove(), "<Shift>Home"));
        AddActions(new SimpleAction("sel-all-beneath", () => MainContext.Instance.FolderContext?.SelectAllBeneath(), "<Shift>End"));
        AddActions(new SimpleAction("reload", () => MainContext.Instance.FolderContext?.Reload(), "<Ctrl>R"));
        AddActions(new BoolAction("showhidden", false, sh => MainContext.Instance.ShowHiddenItems = sh, "<Ctrl>H"));
        AddActions(new BoolAction("fileview", false, sh => MainContext.Instance.ShowPreview = sh, "F3"));

        OnClose(async _ =>
        {
            if (ProgressContext.Instance.IsRunning)
            {
                return true;
            }
            else
            {
                await BackgroundTasks.CancelAllAsync();
                return false;
            }
        });

        OnFinalize(() =>
        {
            Application.Settings.SetInt("width", Width);
            Application.Settings.SetInt("height", Height);
        });
    }

    void ShowDevTools() => view.ShowInspector();

    string GetBackgroundAction(object? value)
    {
        if (value is BackgroundAction ba)
        {
            if (ba == BackgroundAction.ExifDatas)
                return "Bild-Daten werden geholt...";
        }
        return "";
    }    

    readonly FolderView leftFolder = new("Left");
    readonly FolderView rightFolder = new("Right");

    [Widget]
    readonly WebView view = null!;

    [Widget]
    readonly Label labelDirs = null!;

    [Widget]
    readonly Label labelFiles = null!;

    [Widget]
    readonly Label statusText = null!;

    [Widget]
    readonly Label backgroundActionText = null!;

    [Widget]
    readonly Widget actionBar = null!;
}

static class WindowExtensions
{
    public static PreviewMode GetPreviewMode(this int pm)
    => pm == 0
        ? PreviewMode.Picture
        : pm == 1
        ? PreviewMode.PictureLocation
        : PreviewMode.Location;
}
