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
        MainContext.Instance.ChangeFolderContext(leftFolder.Context);
        statusText.Binding("label", nameof(MainContext.StatusBarText));
        // statusText.Binding("visible", nameof(MainContext.StatusChoice), BindingFlags.Default, s => (StatusChoice?)s == StatusChoice.Status);
        labelDirs.Binding("label", nameof(MainContext.CurrentDirectoryCount));
        labelFiles.Binding("label", nameof(MainContext.CurrentFileCount));

        AddActions(new SimpleAction("devtools", ShowDevTools, "<Ctrl><Shift>I"));
        AddActions(new BoolAction("showhidden", false, sh => MainContext.Instance.ShowHiddenItems = sh, "<Ctrl>H"));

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

    readonly FolderView leftFolder = new("Left");
    readonly FolderView rightFolder = new("Right");

    [Widget]
    readonly WebView view = null!;

    [Widget]
    readonly Label statusText = null!;

    [Widget]
    readonly Label labelDirs = null!;

    [Widget]
    readonly Label labelFiles = null!;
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
