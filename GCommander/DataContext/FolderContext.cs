using System.ComponentModel;
using Gtk4DotNet;

class FolderContext : INotifyPropertyChanged
{
    public string Id { get; set; }
    public bool IsLeft { get; set; }

    public FolderContext(string id) => Id = id;

    public string CurrentPath
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                Application.Settings.SetString($"path-{Id}".ToLowerInvariant(), value);
                OnChanged(nameof(CurrentPath));
            }
        }
    } = string.Empty;
    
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

    public string StatusBarText { get => InfoText ?? SelectedPath; }

    public string? InfoText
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

    public string SelectedPath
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
    } = string.Empty;

    public string Restriction
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(Restriction));
            }
        }
    } = string.Empty;

    public BackgroundAction BackgroundAction
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnChanged(nameof(BackgroundAction));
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

    public bool IsEditing { get; set; }

    public void AddHistory(string path)
    {
        if (history.Count == 0 || history[^1] != path)
            history.Add(path);
        historyPosition = history.Count - 1;
    }

    public string? GetHistory(bool forward)
    {
        if (history.Count == 0)
            return null;
        historyPosition = forward 
            ? Math.Min(history.Count - 1, historyPosition + 1)
            : Math.Max(0, historyPosition - 1);
        return history[historyPosition];
    }

    void OnChanged(string name) => PropertyChanged?.Invoke(this, new(name));

    public event PropertyChangedEventHandler? PropertyChanged;

    readonly List<string> history = [];
    int historyPosition = -1;
}