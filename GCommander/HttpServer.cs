using CsTools.Extensions;
using Gtk4DotNet.Extensions;
using WebServerLight;
using WebServerLight.Routing;

static class HttpServer
{
    public static IServer New()
        => WebServer
            .New()
            .Logging(LogLevel.Info)
            .Http(8080)
            .WebsiteFromResource()
            .Route(MethodRoute
                .New(Method.Post, OnPostError)
                    .Add(PathRoute.New("/requests/table-left").Request(FolderView.RequestLeft))
                    .Add(PathRoute.New("/requests/table-right").Request(FolderView.RequestRight))
            //.Add(PathRoute.New("/requests/getdrives").Request(GetDrives))
            //         .Add(PathRoute.New("/requests/getfiles").Request(GetFiles))
            //         .Add(PathRoute.New("/requests/getitemsfinished").Request(GetItemsFinished))
            //         .Add(PathRoute.New("/requests/mount").Request(Mount))
            //         .Add(PathRoute.New("/requests/getaccentcolor").Request(GetAccentColor))
            //         .Add(PathRoute.New("/requests/closewindow").Request(CloseWindow))
            //         .Add(PathRoute.New("/requests/minimize").Request(Minimize))
            //         .Add(PathRoute.New("/requests/maximize").Request(Maximize))
            //         .Add(PathRoute.New("/requests/restore").Request(Restore))
            //         .Add(PathRoute.New("/requests/cmd").Request(Cmd))
            //         .Add(PathRoute.New("/requests/createfolder").Request(CreateFolder))
            //         .Add(PathRoute.New("/requests/delete").Request(DeleteItems))
            //         .Add(PathRoute.New("/requests/flattenitems").Request(FlattenItems))
            //         .Add(PathRoute.New("/requests/copy").Request(Copy))
            //         .Add(PathRoute.New("/requests/onenter").Request(OnEnter))
            //         .Add(PathRoute.New("/requests/openfile").Request(OpenFile))
            //         .Add(PathRoute.New("/requests/rename").Request(Rename))
            //         .Add(PathRoute.New("/requests/extendedrename").Request(ExtendedRename))
            //         .Add(PathRoute.New("/requests/getremotefiles").Request(GetRemoteFiles))
            //         .Add(PathRoute.New("/requests/createremotefolder").Request(CreateRemoteFolder))
            //         .Add(PathRoute.New("/requests/remotedelete").Request(RemoteDelete))
            //         .Add(PathRoute.New("/requests/copyfromremote").Request(CopyFromRemote))
            //         .Add(PathRoute.New("/requests/copytoremote").Request(CopyToRemote))
            //         .Add(PathRoute.New("/requests/addnetworkshare").Request(AddNetworkShare))
            //         .Add(PathRoute.New("/requests/extendcopyitems").Request(ExtendCopyItems))
            //         .Add(PathRoute.New("/requests/seterrortext").Request(SetErrorText))
            //         .Add(PathRoute.New("/requests/removedrive").Request(RemoveDrive))
            )
            .Route(MethodRoute
                .New(Method.Get)
                    .Add(PathRoute.New("/iconfromname").Request(GetIconFromName))
                    .Add(PathRoute.New("/iconfromext").Request(GetIconFromExtension))
                    .Add(PathRoute.New("/file").Request(GetFile))
            //         .Add(PathRoute.New("/track").Request(GetTrack))
            )
            // .UseRange()
            .WebSocket("/events-table-left", LeftEvents)
            .WebSocket("/events-table-right", RightEvents)
            .WebSocket("/mainevents", MainEvents)
            .Build();

    static async Task OnPostError(Exception e, IRequest request)
    {
    }

    static void MainEvents(IWebSocket s) => MainContext.Instance.InitEvents(s);
    static void LeftEvents(IWebSocket s) => FolderView.Left.Context.InitEvents(s);
    static void RightEvents(IWebSocket s) => FolderView.Right.Context.InitEvents(s);

    static async Task<bool> GetIconFromName(IRequest request)
    {
        var subPath = request.SubPath;
        if (subPath == null)
            return true;
        var payload = await Icon.GetFromNameAsync(subPath);
        if (payload.Length == 0)
            payload = await Icon.GetFromNameAsync("application-x-executable", 32);
        await request.SendAsync(payload, payload.IsSvg() ? "image/svg+xml" : "image/png");
        return true;
    }

    static async Task<bool> GetIconFromExtension(IRequest request)
    {
        var subPath = request.SubPath;
        if (subPath == null)
            return false;
        var payload = await Icon.GetFromExtensionAsync(subPath.ToLowerInvariant());
        await request.SendAsync(payload, payload.IsSvg() ? "image/svg+xml" : "image/png", StartTime);
        return true;
    }

    public static async Task<bool> GetFile(IRequest request)
    {
        var subPath = request.SubPath;
        if (subPath == null)
            return false;
        using var stream = File.OpenRead(GetFilePath(subPath));

        await request.SendAsync(stream, stream.Length, subPath?.GetFileExtension()?.ToMimeType() ?? "text/plain");
        return true;
    }

    static string GetFilePath(string path) => $"/{path}";

    static DateTime StartTime { get; } = DateTime.Now;
}

record NoData();