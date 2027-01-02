abstract class Controller : IDisposable
{
    public abstract string Name { get; }
    public FolderContext Context { get; } = null!;

    public static Controller GetFromPath(string? path, Controller? current, FolderContext context)
    {
        if (path == null || path == "/.." || path.Length == 0 || path == RootController.NAME)
            return RootController.Get(current, context);
        // else if(path == FavoriteController.NAME)
        //     return FavoriteController.Get(current, context);
        else
            return DirectoryController.Get(current, context); ;
    }

    public abstract Columns GetColumns();
    public abstract Task<(Item[] Items, int oldPos, int dirCount, int fileCount)> GetItemsAsync(
        string path, bool controllerChanged, bool fromHistory = false);
    public virtual Item[]? Sort(int index, bool descending, bool subcolumn) => null;        
    public virtual (Item[]? Items, int dirs, int files) Refresh() => (null, 0, 0);
    public abstract string OnPosition(string item);
    public virtual bool Process(string item) => false;
    public abstract Task<(Controller Controller, Columns? Columns, string Path, string OldPath)> CheckPathAsync(string item);
    public virtual Task<Change[]?> GetItemChangesAsync() => Task.FromResult<Change[]?>(null);

    protected Controller(FolderContext context) => Context = context;
    protected string GetColumnId() => Context.Id + "-" + Name;

    protected void SetNewPath(string path, bool fromHistory = false)
    {
        if (!fromHistory)
            Context.AddHistory(path);
        Context.CurrentPath = path;
    }

#region IDisposable

    public void Dispose()
    {
        // Ändere diesen Code nicht. Füge Bereinigungscode in der Methode "Dispose(bool disposing)" ein.
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // Verwalteten Zustand (verwaltete Objekte) bereinigen
            }

            // Nicht verwaltete Ressourcen (nicht verwaltete Objekte) freigeben und Finalizer überschreiben
            // Große Felder auf NULL setzen
            disposedValue = true;
        }
    }

    // Finalizer nur überschreiben, wenn "Dispose(bool disposing)" Code für die Freigabe nicht verwalteter Ressourcen enthält
    // ~Controller()
    // {
    //     // Ändere diesen Code nicht. Füge Bereinigungscode in der Methode "Dispose(bool disposing)" ein.
    //     Dispose(disposing: false);
    // }
        
    bool disposedValue;

    #endregion    
} 