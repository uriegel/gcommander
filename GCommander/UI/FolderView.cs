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
        try
        {
            switch (request.SubPath)
            {
                case "init":
                    return await Init(request);
                case "onfocus":
                    MainContext.Instance.ChangeFolderContext(Context);
                    return await NoData(request, true);
                case "getFileChanges":
                    {
                        var _ = await request.DeserializeAsync<NoData>();
                        var items = await Controller.GetItemChangesAsync();
                        await request.SendJsonAsync(new ChangesResult(items));
                        return true;
                    }
                case "process":
                    {
                        var item = await request.DeserializeAsync<RequestItem>();
                        if (item == null || Controller.Process(item.Name))
                            return await NoData(request, false);
                        else
                        {
                            var (controller, cols, newPath, _) = await Controller.CheckPathAsync(item.Name);
                            var (items, oldPos, dirCount, fileCount) = await controller.GetItemsAsync(newPath, controller != Controller);
                            if (Controller != controller)
                            {
                                Controller.Dispose();
                                Controller = controller;
                            }
                            Context.CurrentFileCount = fileCount;
                            Context.CurrentDirectoryCount = dirCount;
                            var itemsResult = new ItemsResult(cols, items, oldPos);
                            await request.SendJsonAsync(new ProcessResult(ItemsResult: itemsResult));
                            return true;
                        }
                    }
                case "onposition":
                    {
                        var item = await request.DeserializeAsync<RequestItem>();
                        if (item != null)
                            Context.SelectedPath = Controller.OnPosition(item.Name);
                        return await NoData(request, false);
                    }
                case "reload":
                    {
                        var _ = await request.DeserializeAsync<NoData>();
                        var (items, oldPos, dirCount, fileCount) = await Controller.GetItemsAsync(Context.CurrentPath, false);
                        Context.CurrentFileCount = fileCount;
                        Context.CurrentDirectoryCount = dirCount;
                        var itemsResult = new ItemsResult(null, items, oldPos);
                        await request.SendJsonAsync(new ProcessResult(ItemsResult: itemsResult));
                        return true;
                    }
                case "refresh":
                    {
                        var _ = await request.DeserializeAsync<NoData>();
                        var (items, dirCount, fileCount) = Controller.Refresh();
                        Context.CurrentFileCount = fileCount;
                        Context.CurrentDirectoryCount = dirCount;
                        var itemsResult = new ItemsResult(null, items ?? [], 0);
                        await request.SendJsonAsync(new ProcessResult(ItemsResult: itemsResult));
                        return true;
                    }
                case "history":
                    {
                        var forward = await request.DeserializeAsync<HistoryOption>();
                        var newPath = Context.GetHistory(forward?.Forward == true);
                        ItemsResult? itemsResult = null;
                        if (newPath != null)
                        {
                            var oldController = Controller;
                            Controller = Controller.GetFromPath(newPath, oldController, Context);
                            var cols = Controller != oldController ? Controller.GetColumns() : null;
                            var (items, newPos, dirs, files) = await Controller.GetItemsAsync(newPath, false, true);
                            Context.CurrentFileCount = files;
                            Context.CurrentDirectoryCount = dirs;
                            itemsResult = items != null ? new ItemsResult(cols, items, newPos) : null;
                        }
                        await request.SendJsonAsync(itemsResult);
                        return true;
                    }
                case "sort":
                    {
                        var param = await request.DeserializeAsync<SortParams>();
                        var items = Controller.Sort(param!.Column, param.Descending, param.Subcolumn == true);
                        var itemsResult = items != null ? new ItemsResult(null, items, 0) : null;
                        await request.SendJsonAsync(new ProcessResult(ItemsResult: itemsResult));
                        return true;
                    }
                default:
                    return await NoData(request, true);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error in request: {e}");
            await request.Send404Async();
            return true;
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
    static async Task<bool> NoData(IRequest request, bool consumeInput)
    {
        if (consumeInput)
            _ = await request.DeserializeAsync<NoData>();    
        await request.SendJsonAsync(new object());
        return true;
    }
}