using System.ComponentModel;

class MainContext : INotifyPropertyChanged
{
    public static MainContext Instance = new();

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
            if (this.folderContext != null)
                this.folderContext.PropertyChanged -= FolderContextPropertyChanged;
            this.folderContext = folderContext;
            this.folderContext.PropertyChanged += FolderContextPropertyChanged;
            CurrentDirectoryCount = folderContext.CurrentDirectoryCount;
            CurrentFileCount = folderContext.CurrentFileCount;
            SelectedPath = folderContext.SelectedPath;
            StatusBarText = folderContext.StatusBarText;
            ExifData = folderContext.ExifData;
            BackgroundAction = folderContext.BackgroundAction;
            // SelectedFiles = folderContext.SelectedFiles;
        }
    }

    void FolderContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (folderContext != null)
            switch (e.PropertyName)
            {
                case nameof(CurrentDirectoryCount):
                    CurrentDirectoryCount = folderContext.CurrentDirectoryCount;
                    break;
                case nameof(CurrentFileCount):
                    CurrentFileCount = folderContext.CurrentFileCount;
                    break;
                case nameof(StatusBarText):
                    StatusBarText = folderContext.StatusBarText;
                    break;
                case nameof(ExifData):
                    ExifData = folderContext.ExifData;
                    break;
                // case nameof(SelectedFiles):
                //     SelectedFiles = folderContext.SelectedFiles;
                //     break;
                case nameof(BackgroundAction):
                    BackgroundAction = folderContext.BackgroundAction;
                    break;
            }
    }

    FolderContext? folderContext;

    void OnChanged(string name) => PropertyChanged?.Invoke(this, new(name));
}

enum PreviewMode
{
    Picture,
    PictureLocation,
    Location
}