using System.ComponentModel;
using Gtk4DotNet;
using WebServerLight;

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
                PathChanged(value);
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

    public string SelectedPath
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

    public void InitEvents(IWebSocket s)
    {
        socket = s;
        PathChanged(CurrentPath);
    } 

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

    public async void FocusInput() => SendJsonEvent(Events.FocusInput());
    public async void SelectAll() => SendJsonEvent(Events.SendCommand("selectall"));
    public async void SelectNone() => SendJsonEvent(Events.SendCommand("selectnone"));
    public async void SelectAllAbove() => SendJsonEvent(Events.SendCommand("selectallabove"));
    public async void SelectAllBeneath() => SendJsonEvent(Events.SendCommand("selectallbeneath"));
    public async void Reload() => SendJsonEvent(Events.SendCommand("reload"));
    public async void Refresh() => SendJsonEvent(Events.SendCommand("refresh"));

    public event PropertyChangedEventHandler? PropertyChanged;

    void PathChanged(string path) => SendJsonEvent(Events.PathChanged(path));
    

    async void SendJsonEvent(Events evt)
    {
        if (socket != null)
            await socket.SendJson(evt);
    }

    readonly List<string> history = [];
    int historyPosition = -1;
    IWebSocket? socket;
}