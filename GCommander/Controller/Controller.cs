abstract class Controller
{
    public abstract string Name { get; }
    public FolderContext Context { get; } = null!;

    public abstract Columns GetColumns();
    public abstract Task<(Item[] Items, int oldPos, int dirCount, int fileCount)> GetItemsAsync(
        string path, bool controllerChanged, bool fromHistory = false);
    public abstract string OnPosition(int pos);
    public virtual bool Process(int pos) => false;
    public abstract (Controller Controller, Columns? Columns, string Path, string OldPath) CheckPath(int pos);

    protected Controller(FolderContext context) => Context = context;
    protected string GetColumnId() => Context.Id + "-" + Name;  
    
    protected void SetNewPath(string path, bool fromHistory = false)
    {
        if (!fromHistory)
            Context.AddHistory(path);
        Context.CurrentPath = path;
    }
}