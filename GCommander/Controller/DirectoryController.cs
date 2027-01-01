using CsTools.Extensions;

class DirectoryController : Controller
{
    public override string Name { get; } = "File";

    public static DirectoryController Get(Controller? current, FolderContext context)
    => current is DirectoryController dirController
        ? dirController
        : new DirectoryController(context.SideEffect(_ => current?.Dispose()));

    public DirectoryController(FolderContext context) : base(context) { }

    public override (Controller Controller, Columns? Columns, string Path, string OldPath) CheckPath(string item)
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
        // var enableEvents = watcher.Path == "";
        // watcher.Path = Context.CurrentPath;  
        // if (enableEvents)
        //     watcher.EnableRaisingEvents = true;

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
                // watcher.Dispose();
            }

            // Nicht verwaltete Ressourcen (nicht verwaltete Objekte) freigeben und Finalizer überschreiben
            // Große Felder auf NULL setzen
            disposedValue = true;
        }
    }

    bool disposedValue;

    #endregion    
}
