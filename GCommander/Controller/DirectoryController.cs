using CsTools.Extensions;

class DirectoryController : Controller
{
    public override string Name { get; } = "File";

    public static DirectoryController Get(Controller? current, FolderContext context)
    => current is DirectoryController dirController
        ? dirController
        : new DirectoryController(context.SideEffect(_ => current?.Dispose()));

    public DirectoryController(FolderContext context) : base(context) 
    {
        watcher.Created += WatchCreated;
        watcher.Deleted += WatchDeleted;
        watcher.Changed += WatchChanged;
        watcher.Renamed += WatchRenamed;
        watcher.NotifyFilter = NotifyFilters.CreationTime
                    | NotifyFilters.DirectoryName
                    | NotifyFilters.FileName
                    | NotifyFilters.LastWrite 
                    | NotifyFilters.Size;
    }    

    public override async Task<(Controller Controller, Columns? Columns, string Path, string OldPath)> CheckPathAsync(string item)
    {
        return item == "root" || item == ""
            ? NewRootController()
            : item != ".."
            ? (this, null, Context.CurrentPath.AppendPath(item), "")
            : new DirectoryInfo(Context.CurrentPath).Parent?.FullName is string newPath
            ? (this, null, newPath, Context.CurrentPath)
            : NewRootController();

        (Controller, Columns?, string, string) NewRootController()
        {
            var controller = new RootController(Context);
            return (controller, controller.GetColumns(), "", Context.CurrentPath);
        }
    }

    public override Columns GetColumns()
        => new(GetColumnId(), true, [
            new("Name", SubColumn: "Erw.", Sortable: true),
            new("Datum", Sortable: true),
            new("Größe", true, Sortable: true)
        ]);

    public override async Task<(Item[] Items, int oldPos, int dirCount, int fileCount)> GetItemsAsync(string path, bool controllerChanged, bool fromHistory = false)
    {
        var dirInfo = new DirectoryInfo(path);
        var dirItems = dirInfo
            .GetDirectories()
            .Select(DirectoryItem.Create)
            .ToArray();
        var fileItems = dirInfo
            .GetFiles()
            .Select(FileItem.Create)
            .ToArray();
        var fromPath = !controllerChanged && dirInfo.FullName.Length < Context.CurrentPath.Length ? Context.CurrentPath[dirInfo.FullName.Length..].Trim('/') : null;
        SetNewPath(dirInfo.FullName, fromHistory);
        items = ((ItemBase[])[new ParentItem(), .. dirItems, .. fileItems]).ToDictionary(n => n.Name);
        changes?.Dispose();
        changes = new();
        extendedFileInfos?.Dispose();
        extendedFileInfos = new(changes, Context.CurrentPath, Context, items.Values.SelectFilterNull(n => n as FileItem));
        (viewItems, var oldPos) = MapViewItems(fromPath);
        
        var enableEvents = watcher.Path == "";
        watcher.Path = Context.CurrentPath;  
        if (enableEvents)
            watcher.EnableRaisingEvents = true;

        return (MapItems(), oldPos, viewItems.Count(n => n is DirectoryItem), viewItems.Count(n => n is FileItem));    }

    public override Item[]? Sort(int index, bool descending, bool subcolumn)
    {
        sortIndex = index;
        sortDescending = descending;
        sortSubcolumn = subcolumn;
        var (items, _, _) = Refresh();
        return items;
    }

    public override string OnPosition(string item)
        => Context.CurrentPath.AppendPath(item);

    public override async Task<Change[]?> GetItemChangesAsync()
        => await (changes?.GetItemsAsync()
            ?? Task.FromResult<Change[]?>(null));

    public override (Item[] Items, int dirs, int files) Refresh()
    {
        (viewItems, _) = MapViewItems(null);
        return (MapItems(), viewItems.Count(n => n is DirectoryItem), viewItems.Count(n => n is FileItem));
    }

    (ItemBase[], int) MapViewItems(string? fromPath)
    {
        var filtered = items.Values
            .Where(n => MainContext.Instance.ShowHiddenItems || !n.IsHidden)
            .Order(new ItemsComparer(sortIndex, sortSubcolumn, sortDescending))
            .ToArray();
        var oldPos = fromPath != null ? filtered.TakeWhile(n => n.Name != fromPath).Count() : 0;
        return (filtered, oldPos);
    }

    Item[] MapItems()
        => [.. viewItems.Select(n =>
            n switch
            {
                ParentItem p => new Item(p.Name, n.GetIcon(Context.CurrentPath), ["", "", ""]),
                DirectoryItem d => Item.Get(d),
                FileItem f => Item.Get(f, Context.CurrentPath),
                _ => throw new Exception("Unknown ItemBase")
            })];

    void WatchCreated(object _, FileSystemEventArgs e)
    {
        Console.WriteLine($"Created: {e.Name}");
        try
        {
            var isFile = File.Exists(e.FullPath);
            var newItem = isFile 
                ? (ItemBase)FileItem.Create(new FileInfo(e.FullPath)) 
                : DirectoryItem.Create(new DirectoryInfo(e.FullPath));
            items.TryAdd(newItem.Name, newItem);
            (viewItems, _) = MapViewItems(null);
            if (isFile)
                Context.CurrentFileCount = Context.CurrentFileCount + 1;
            else
                Context.CurrentDirectoryCount = Context.CurrentDirectoryCount + 1;
            var pos = viewItems.TakeWhile(n => n.Name != e.Name).Count();
            
            var selectedItem = Context.SelectedPath.SubstringAfterLast('\\');
            var selpos = viewItems.TakeWhile(n => n.Name != selectedItem).Count();
            if (selpos == viewItems.Length)
                selpos = 0;

            var item = isFile 
                ? Item.Get((newItem as FileItem)!, Context.CurrentPath)
                : Item.Get((newItem as DirectoryItem)!);
            if (MainContext.Instance.ShowHiddenItems || !item.Hidden)
            {
                changes?.AddCreateItem(item, pos, selpos);

                if (newItem is FileItem fileItem)
                    changes?.QueueMetadata(fileItem, e.FullPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not create changed: {ex}");
        }
    }

    void WatchDeleted(object _, FileSystemEventArgs e)
    {
        Console.WriteLine($"Deleted: {e.Name}");
        try
        {
            var selectedItem = Context.SelectedPath.SubstringAfterLast('\\');
            var pos = viewItems.TakeWhile(n => n.Name != selectedItem).Count();
            if (pos == viewItems.Length)
                pos = 0;
            var delPos = viewItems.TakeWhile(n => n.Name != e.Name).Count();
            var isFile = e.Name != null && items.TryGetValue(e.Name, out var val) && val is FileItem;
            if (e.Name != null)
                items.Remove(e.Name);
            (viewItems, _) = MapViewItems(null);
            if (isFile)
                Context.CurrentFileCount = Context.CurrentFileCount - 1;
            else
                Context.CurrentDirectoryCount = Context.CurrentDirectoryCount - 1;
            if (pos > delPos)
                pos--;
            changes?.AddDeletedItem(delPos, pos);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not delete changed: {ex}");
        }
    }

    void WatchRenamed(object _, RenamedEventArgs e)
    {
        try
        {
            ItemBase? oldItem = null;
            if ((e.OldName == null || items.TryGetValue(e.OldName, out oldItem)) == false)
            {
                WatchCreated(this, new FileSystemEventArgs(WatcherChangeTypes.Created, e.FullPath, e.Name));
                return;
            }
            if (e.OldName == null || oldItem == null)
                return;
            var oldPos = Array.IndexOf(viewItems, oldItem);
            var newItem = oldItem with { Name = e.Name ?? "" };

            items.TryAdd(newItem.Name, newItem);
            if (e.OldName != null)
                items.Remove(e.OldName);

            var selectedItem = Context.SelectedPath.SubstringAfterLast('\\');

            (viewItems, _) = MapViewItems(null);

            var selpos = viewItems.TakeWhile(n => n.Name != selectedItem).Count();
            if (selpos == viewItems.Length)
                selpos = 0;
            var newPos = Array.IndexOf(viewItems, newItem);
            
            var item = oldItem is FileItem
                ? Item.Get((newItem as FileItem)!, Context.CurrentPath)
                : Item.Get((newItem as DirectoryItem)!);
            changes?.AddRenameItem(item, oldPos, newPos, selpos);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not rename changed: {ex}");
        }
    }

    void WatchChanged(object _, FileSystemEventArgs e)
    {
        Console.WriteLine($"Changed: {e.Name}");

        if ((e.Name != null && items.TryGetValue(e.Name, out var item)) == false)
            return;
        if (item is DirectoryItem di)
        {
            var dirInfo = new DirectoryInfo(e.FullPath);
            di.DateTime = dirInfo.LastWriteTime;
            changes?.AddChangedItem(Item.Get(di));
        }
        else if (item is FileItem fi)
        {
            var fileInfo = new FileInfo(e.FullPath);
            fi.DateTime = fileInfo.LastWriteTime;
            try
            {
                fi.Size = fileInfo.Length;
                Console.WriteLine($"Changed: {fileInfo.LastWriteTime} {fileInfo.Length}");
                changes?.AddChangedItem(Item.Get(fi, Context.CurrentPath));

                changes?.QueueMetadata(fi, e.FullPath);
            }
            catch (System.IO.FileNotFoundException fnfe) 
            {
                Console.WriteLine(fnfe);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }

    readonly FileSystemWatcher watcher = new();

    Dictionary<string, ItemBase> items = null!;
    ItemBase[] viewItems = null!;
    int sortIndex;
    bool sortDescending = false;
    bool sortSubcolumn = false;
    ExtendedFileInfos? extendedFileInfos;
    FileChanges? changes;

    #region IDispose

    protected override void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // Verwalteten Zustand (verwaltete Objekte) bereinigen
                watcher.Dispose();
            }

            // Nicht verwaltete Ressourcen (nicht verwaltete Objekte) freigeben und Finalizer überschreiben
            // Große Felder auf NULL setzen
            disposedValue = true;
        }
    }

    bool disposedValue;

    #endregion    
}
