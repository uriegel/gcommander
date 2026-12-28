class FolderView
{
    public string Id { get; init; }

    public Controller Controller { get; private set; } = new RootController();
    
    public FolderView(string id)
    {
        Id = id;
        // TODO get controller from last time
    }
}