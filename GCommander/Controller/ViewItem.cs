using CsTools.Extensions;

abstract record ItemBase(string Name, bool IsHidden)
{
    public abstract string GetIcon(string path);
}
record ParentItem() : ItemBase("..", false)
{
    public override string GetIcon(string path) => "iconfromname/go-up";
}
record DirectoryItem(string Name, bool IsHidden) : ItemBase(Name, IsHidden)
{
    public DateTime DateTime { get; set; }
    public static DirectoryItem Create(DirectoryInfo info) => new(info.Name, info.IsHidden()) { DateTime = info.LastWriteTime };
    public override string GetIcon(string path) => "iconfromname/folder-open";
}
record FileItem(string Name, bool IsVisible) : ItemBase(Name, IsVisible)
{
    public long Size { get; set; }
    public DateTime DateTime { get; set; }
    public ExifData? ExifData { get; set; }
    public static FileItem Create(FileInfo info) => new(info.Name, info.IsHidden())
    { 
        Size = info.Length,
        DateTime = info.LastWriteTime
    };
    public override string GetIcon(string path)
        => $"iconfromext/{Name.GetFileExtension()}";
}

static class ViewItemExtensions
{
    public static bool IsHidden(this FileSystemInfo info)
        => (info.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden || info.Name.StartsWith('.');
}
