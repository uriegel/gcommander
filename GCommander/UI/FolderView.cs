using WebServerLight;

class FolderView
{
    public static FolderView Left { get; private set; } = null!;
    public static FolderView Right { get; private set; } = null!;

    public string Id { get; init; }

    public Controller Controller { get; private set; } = new RootController();

    public FolderView(string id)
    {
        Id = id;
        if (id == "Left")
            Left = this;
        else
            Right = this;
        // TODO get controller from last time
    }

    public static Task<bool> RequestLeft(IRequest request) => Left.Request(request);
    public static Task<bool> RequestRight(IRequest request) => Right.Request(request);

    Task<bool> Request(IRequest request)
    {
        switch (request.SubPath)
        {
            case "init":
                return Init(request);
            default: 
                return NoData(request);
        }
    }

    async Task<bool> Init(IRequest request)
    {
        _ = await request.DeserializeAsync<NoData>();
        await request.SendJsonAsync(new Object());
        return true;
    }
    static async Task<bool> NoData(IRequest request)
    {
        var nodata = await request.DeserializeAsync<NoData>();
        await request.SendJsonAsync(new object());
        return true;
    }
}