using System.ComponentModel;
using Gtk4DotNet;
using WebServerLight;

class FolderView
{
    public static FolderView Left { get; private set; } = null!;
    public static FolderView Right { get; private set; } = null!;

    public FolderContext Context { get; }
    public string Id { get; init; }

    public Controller Controller { get; private set; }

    public FolderView(string id)
    {
        Id = id;
        if (id == "Left")
            Left = this;
        else
            Right = this;
        Context = new FolderContext(Id);
        var initpath = Application.Settings.GetString($"path-{Context.Id}".ToLowerInvariant()) ?? "";
        Controller = Controller.GetFromPath(initpath, null, Context);
    }

    public static Task<bool> RequestLeft(IRequest request) => Left.Request(request);
    public static Task<bool> RequestRight(IRequest request) => Right.Request(request);

    public void SelectionChanged(int pos)
    {   
        // CurrentPos = pos;
        // Context.SelectedPath = Controller.GetItemPath(pos);
        // Context.ExifData = Controller.GetExifData(CurrentPos);
    }

    async Task<bool> Request(IRequest request)
    {
        switch (request.SubPath)
        {
            case "init":
                return await Init(request);
            case "onfocus":
                MainContext.Instance.ChangeFolderContext(Context);
                return await NoData(request);
            case "getFileChanges":
            {
                var _ = await request.DeserializeAsync<NoData>();
                var items = await Controller.GetItemChangesAsync();
                await request.SendJsonAsync(new ChangesResult(items));
                return true;
            }
            default:
            {
                if (request.SubPath?.StartsWith("process") == true)
                {
                    var pos = int.Parse(request.SubPath[8..]);
                    if (Controller.Process(pos))
                        return await NoData(request);
                    else
                    {
                        var (controller, cols, newPath, _) = Controller.CheckPath(pos);
                        var (items, oldPos, dirCount, fileCount) = await controller.GetItemsAsync(newPath, controller != this.Controller);
                        if (Controller != controller)
                        {
                            //Controller.Dispose();
                            Controller = controller;
                        }
                        Context.CurrentFileCount = fileCount;
                        Context.CurrentDirectoryCount = dirCount;
                        var itemsResult = new ItemsResult(cols, items, oldPos);
                        var nodata = await request.DeserializeAsync<NoData>();
                        await request.SendJsonAsync(new ProcessResult(ItemsResult: itemsResult));
                        return true;
                    }
                }
                else if (request.SubPath?.StartsWith("onposition") == true)
                {
                    var pos = int.Parse(request.SubPath[11..]);
                    Context.SelectedPath = Controller.OnPosition(pos);
                    return await NoData(request);
                }
            }
            return await NoData(request);
        }
    }

    async Task<bool> Init(IRequest request)
    {
        _ = await request.DeserializeAsync<NoData>();
        var columns = Controller.GetColumns();
        var initpath = Application.Settings.GetString($"path-{Context.Id}".ToLowerInvariant()) ?? "";
        (var items, _, var dirs, var files) = await Controller.GetItemsAsync(initpath, true);
        Context.CurrentDirectoryCount = dirs;
        Context.CurrentFileCount = files;
        var itemsResult = new ItemsResult(columns, items, 0);
        await request.SendJsonAsync(itemsResult);
        return true;
    }
    static async Task<bool> NoData(IRequest request)
    {
        var nodata = await request.DeserializeAsync<NoData>();
        await request.SendJsonAsync(new object());
        return true;
    }
}