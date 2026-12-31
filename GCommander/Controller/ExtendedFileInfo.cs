using CsTools.Extensions;

using System.Diagnostics;

class ExtendedFileInfos : IDisposable
{
    public ExtendedFileInfos(FileChanges changes, string path, FolderContext context, IEnumerable<FileItem> items)
    {
        this.changes = changes;
        context.BackgroundAction = BackgroundAction.ExifDatas;
        task = Task.Run(() => GetAsync(path, context, items));
        task.GetAwaiter().OnCompleted(() => context.BackgroundAction = BackgroundAction.None);
    }

    async Task GetAsync(string path, FolderContext context, IEnumerable<FileItem> items)
    {
        var stoppwatch = Stopwatch.StartNew();
        var extendedItems = items.Where(IsExif);
        await foreach (var extendedItem in extendedItems.ToAsyncEnumerable()) 
        {
            if (cancellation.IsCancellationRequested)
                return;

            var info = ExifReader.GetExifData(path.AppendPath(extendedItem.Name));
            if (info != null)
            {
                extendedItem.ExifData = info;
                changes.AddChangedItem(Item.Get(extendedItem, path));
            }
        }
        var timeNeeded = stoppwatch.Elapsed;
        Debug.WriteLine($"Get extended needed {timeNeeded.TotalMilliseconds} ms");
    }

    static bool IsExif(FileItem item)
    {
        var ext = item.Name.GetFileExtension();
        return string.Compare(ext, ".jpg", StringComparison.OrdinalIgnoreCase) == 0
           || string.Compare(ext, ".png", StringComparison.OrdinalIgnoreCase) == 0;
    }

    readonly FileChanges changes;
    readonly CancellationTokenSource cancellation = new();
    readonly Task task;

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
                cancellation.Cancel();
            }

            // Nicht verwaltete Ressourcen (nicht verwaltete Objekte) freigeben und Finalizer überschreiben
            // Große Felder auf NULL setzen
            disposedValue = true;
        }
    }


    // Finalizer nur überschreiben, wenn "Dispose(bool disposing)" Code für die Freigabe nicht verwalteter Ressourcen enthält
    // ~ExtendedFileInfos()
    // {
    //     // Ändere diesen Code nicht. Füge Bereinigungscode in der Methode "Dispose(bool disposing)" ein.
    //     Dispose(disposing: false);
    // }

    bool disposedValue;

    #endregion
}

