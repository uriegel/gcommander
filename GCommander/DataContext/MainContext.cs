using System.ComponentModel;
using Gtk4DotNet;
using WebServerLight;

class MainContext : INotifyPropertyChanged
{
    public static MainContext Instance = new();

    public FolderContext? FolderContext { get; private set; }
    public FolderContext? FolderLeft { get; set; }
    public FolderContext? FolderRight { get; set; }

    public string? StatusBarText
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(StatusBarText));
            }
        }
    }

    public string? SelectedPath
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(SelectedPath));
                if (ShowPreview)
                    SendSelectedPath(value ?? "");
            }
        }
    }

    public bool ViewerVisible
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(ViewerVisible));
            }
        }
    }

    public int CurrentFileCount 
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(CurrentFileCount));
            }
        }
    }
    
    public int CurrentDirectoryCount
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(CurrentDirectoryCount));
            }
        }
    }

    public bool ShowHiddenItems
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(ShowHiddenItems));
                FolderLeft?.Refresh();
                FolderRight?.Refresh();
            }
        }
    }

    public bool ShowPreview
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(ShowPreview));
                SendPreview(value);
                if (value)
                    SendSelectedPath(SelectedPath ?? "");
            }
        }
    }
    
    public string ErrorText
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(ErrorText));
                if (value != "")
                {
                    Reset();
                    async void Reset()
                    {
                        await Task.Delay(6000);
                        ErrorText = "";
                    }
                }
            }
        }
    } = "";

    public int SelectedFiles
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(SelectedFiles));
                OnChanged(nameof(StatusChoice));
            }
        }
    }

    public PreviewMode PreviewMode
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(PreviewMode));
            }
        }
    }
    
    public BackgroundAction BackgroundAction
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(BackgroundAction));
                OnChanged(nameof(StatusChoice));
            }
        }
    }

    public ExifData? ExifData
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(ExifData));
            }
        }
    }    

    public StatusChoice StatusChoice
    {
        get => BackgroundAction != BackgroundAction.None
                ? StatusChoice.BackgroundAction
                : SelectedFiles > 0
                ? StatusChoice.SelectedItems
                : StatusChoice.Status;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void ChangeFolderContext(FolderContext? folderContext)
    {
        if (folderContext != null)
        {
            FolderContext?.PropertyChanged -= FolderContextPropertyChanged;
            FolderContext = folderContext;
            FolderContext.PropertyChanged += FolderContextPropertyChanged;
            CurrentDirectoryCount = folderContext.CurrentDirectoryCount;
            CurrentFileCount = folderContext.CurrentFileCount;
            SelectedPath = folderContext.SelectedPath;
            ExifData = folderContext.ExifData;
            BackgroundAction = folderContext.BackgroundAction;
            // TODO SelectedFiles = folderContext.SelectedFiles;
        }
    }

    public void InitEvents(IWebSocket s) => socket = s;

    void FolderContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (FolderContext != null)
            switch (e.PropertyName)
            {
                case nameof(CurrentDirectoryCount):
                    CurrentDirectoryCount = FolderContext.CurrentDirectoryCount;
                    break;
                case nameof(CurrentFileCount):
                    CurrentFileCount = FolderContext.CurrentFileCount;
                    break;
                case nameof(SelectedPath):
                    SelectedPath = FolderContext.SelectedPath;
                    break;
                case nameof(ExifData):
                    ExifData = FolderContext.ExifData;
                    break;
                // case nameof(SelectedFiles):
                //     SelectedFiles = folderContext.SelectedFiles;
                //     break;
                case nameof(BackgroundAction):
                    BackgroundAction = FolderContext.BackgroundAction;
                    break;
            }
    }

    void SendPreview(bool show) => SendJsonEvent(Events.SendPreview(show));
    void SendSelectedPath(string path) => SendJsonEvent(Events.SendSelectedPath(path));

    async void SendJsonEvent(Events evt)
    {
        if (socket != null)
            await socket.SendJson(evt);
    }

    void OnChanged(string name)
        => Gtk.BeginInvoke(200, () => PropertyChanged?.Invoke(this, new(name)));

    IWebSocket? socket;
}

enum PreviewMode
{
    Picture,
    PictureLocation,
    Location
}