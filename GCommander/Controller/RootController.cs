using System.Text.Json;
using System.Text.Json.Serialization;
using CsTools.Extensions;
using Gtk4DotNet;
using static CsTools.ProcessCmd;

class RootController : Controller
{
    public static string NAME { get => "root"; }
    public override string Name { get; } = NAME;

    public static RootController Get(Controller? current, FolderContext context)
        => current is RootController rootController
            ? rootController
            : new RootController(context.SideEffect(_ => current?.Dispose()));

    public RootController(FolderContext context) : base(context) => StartMonitoring();

    public override Columns GetColumns()
        => new(GetColumnId(), false, [
            new("Name"),
            new("Bezeichnung"),
            new("Mount"),
            new("%", true),
            new("Größe", true)
        ]);

    public override async Task<(Item[] Items, int oldPos, int dirCount, int fileCount)> GetItemsAsync(
        string path, bool controllerChanged, bool fromHistory = false)
    {
        RootItem[] items = [new RootItem("~", "home", 0, CsTools.Directory.GetHomeDir(), true, "user-home", null, DriveType.HOME),
            // TODO new RootItem("zzzfav", "Favoriten", null, FavoriteController.Name, true, "starred", null, DriveType.HOME),
            // TODO new RootItem("zzzext", "Zugriff auf externe Geräte", null, RemotesController.Name, true, "phone", null, DriveType.HOME),
            .. from drive in JsonSerializer.Deserialize<DrivesResult>(
                    await RunAsync("lsblk", "--json --bytes -o NAME,UUID,LABEL,FSTYPE,MOUNTPOINT,SIZE,TRAN,RM,FSUSE%"), Json.Defaults
                )?.Blockdevices
            where drive.Fstype != "squashfs"
            from child in drive.Children ?? [drive]
            orderby child.Mountpoint == null
            select new RootItem(
                child.Name,
                child.Label,
                child.Size,
                child.Mountpoint ?? "",
                child.Mountpoint?.Length > 0,
                (child.Tran ?? drive.Tran).GetIconName(child.Rm),
                child.Uuid,
                (child.Tran ?? drive.Tran).GetDriveType(child.Rm),
                child.Fsuse?.Length > 0 ? int.Parse(child.Fsuse[..^1]) : null,
                child.Rm) ];
        SetNewPath(Name, fromHistory);
        this.items = items.ToDictionary(n => n.Name);
        return ([.. items.Select((n, i) => new Item(n.Name, $"iconfromname/{n.IconName}", [
            n.Description,
            n.mountPoint,
            n.Use.HasValue ? $"{n.Use.Value}%" : "",
            n.Size.FormatSize().EmptyWhen0()
          ], null, !n.IsMounted)),
            //new(FavoriteController.NAME, "iconfromname/Starred", ["Favoriten"])
        ], 0, items.Length, 0);
    }

    public override (Controller Controller, Columns? Columns, string Path, string OldPath) CheckPath(string item)
    {
        var controller =
            new DirectoryController(Context);
        // : pos == items.Length
        // ? (Controller)new FavoriteController(Context)
        // new DirectoryController(Context);
        var columns = controller.GetColumns();
        return (controller, columns, items.TryGetValue(item, out var n) ? n.mountPoint : item, Name);
    }

    public override string OnPosition(string item) => item;

    void StartMonitoring()
    {
        volumeMonitor = VolumeMonitor.Get();
        volumeMonitor.OnDriveConnected(Refresh);
        volumeMonitor.OnDriveDisconnected(Refresh);
        volumeMonitor.OnMountAdded(Refresh);
        volumeMonitor.OnMountRemoved(Refresh);
        volumeMonitor.OnVolumeRemoved(Refresh);
    }

    async new void Refresh()
    {
        await locker.WaitAsync();
        try
        {
            var items = await GetItemsAsync("", false, false);
        }
        finally
        {
            locker.Release();
        }
    }

    Dictionary<string, RootItem> items = [];

    readonly SemaphoreSlim locker = new(1, 1);

    VolumeMonitor? volumeMonitor;

    #region IDisposable

    protected override void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                volumeMonitor?.Dispose();
            }

            // Free unmanaged resources owned by DerivedClass

            disposed = true;
        }

        base.Dispose(disposing);
    }
    bool disposed;

    #endregion    
}

record DrivesResult(Device[] Blockdevices);
record Device(
    Device[]? Children,
    string Name,
    string? Uuid,
    string Fstype,
    string Label,
    string? Mountpoint,
    long Size,
    string? Tran,
    [property: JsonPropertyName("fsuse%")]
    string? Fsuse,
    bool Rm);

static class RootItemExtensions
{
    public static string GetIconName(this string? tran, bool removable)
        => (tran, removable) switch
        {
            ("sata", _) => "drive-harddisk-solidstate",
            ("usb", false) => "drive-harddisk-usb",
            ("usb", true) => "drive-removable-media-usb",
            _ => "drive-harddisk"
        };

    public static string GetDriveType(this string? tran, bool removable)
        => (tran, removable) switch
        {
            ("sata", _) => DriveType.SATA,
            ("usb", false) => DriveType.HARDDRIVE_USB,
            ("usb", true) => DriveType.REMOVABLE_USB,
            _ => DriveType.HARDDRIVE
        };

    public static string RemoveZzz(this string name)
        => name.StartsWith("zzz")
            ? name[3..]
            : name;

    public static string EmptyWhen0(this string value) => value == "0" ? "" : value;
}

