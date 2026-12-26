using Gtk4DotNet;
using System.ComponentModel;
using System.Reactive.Linq;

class Viewer : Stack
{
    public Viewer(Builder builder, string name, nint parent)
        : base(builder, name, widget => ReplacePlaceHolder(parent, widget))
    {
        Visible = false;

        this["visible"].OnNotify += () =>
        {
            try
            {
                if (Visible)
                {
                    if (IsImage(fileName))
                        SetImage();
                    else if (IsVideo(fileName))
                        SetVideo();
                    else if (IsPdf(fileName))
                        SetPdf();
                    else if (IsTrack(fileName))
                        SetTrack();
                    else
                        SetNothing();
                }
                else
                    SetNothing();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Exception on Visible: {ex}");
            }
        };

        MainContext.Instance.PropertyChanged += (_, e) =>
        {
            try
            {
                if (e.PropertyName == nameof(MainContext.PreviewMode))
                {
                    switch (MainContext.Instance.PreviewMode)
                    {
                        case PreviewMode.Picture:
                            image.Visible = true;
                            location.Visible = false;
                            break;
                        case PreviewMode.PictureLocation:
                            image.Visible = true;
                            location.Visible = true;
                            break;
                        case PreviewMode.Location:
                            image.Visible = false;
                            location.Visible = true;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Exception on Preview: {ex}");
            }
        };

        var observer = Observable.FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                handler => MainContext.Instance.PropertyChanged += handler,
                handler => MainContext.Instance.PropertyChanged -= handler)
            .Where(e => e.EventArgs.PropertyName == nameof(MainContext.SelectedPath))
            .Select(n => MainContext.Instance.SelectedPath)
            .Throttle(TimeSpan.FromMilliseconds(150));

        imageObserver = observer.
            Where(IsImage)
            .Subscribe(file =>
            {
                try
                {
                    fileName = file;
                    SetImage();
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine($"Exception on image: {e}");
                }
            });
                

        videoObserver = observer.
            Where(IsVideo)
            .Subscribe(file =>
            {
                try
                {
                    fileName = file;
                    SetVideo();
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine($"Exception on video: {e}");
                }
            });

        trackObserver = observer.
            Where(IsTrack)
            .Subscribe(file =>
            {
                try
                {
                    fileName = file;
                    SetTrack();
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine($"Exception on track: {e}");
                }
            });

        pdfObserver = observer.
            Where(IsPdf)
            .Subscribe(file =>
            {
                try
                {
                    fileName = file;
                    SetPdf();
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine($"Exception on pdf: {e}");
                }
            });

        noObserver = observer.
            Where(IsNotViewable)
            .Subscribe(_ =>
            {
                try
                {
                    fileName = null;
                    SetNothing();
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine($"Exception on not viewable: {e}");
                }
            });

        OnFinalize(() =>
        {
            imageObserver.Dispose();
            videoObserver.Dispose();
            pdfObserver.Dispose();
            trackObserver.Dispose();
            noObserver.Dispose();
        });
    }

    static bool IsImage(string? file) 
        => file?.EndsWith(".jpg", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".jpeg", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".png", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".heic", StringComparison.InvariantCultureIgnoreCase) == true;

    static bool IsVideo(string? file)
        => file?.EndsWith(".mp4", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".mkv", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".avi", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".3gp", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".mov", StringComparison.InvariantCultureIgnoreCase) == true
        || file?.EndsWith(".webm", StringComparison.InvariantCultureIgnoreCase) == true;

    static bool IsPdf(string? file)
        => file?.EndsWith(".pdf", StringComparison.InvariantCultureIgnoreCase) == true;

    static bool IsTrack(string? file)
        => file?.EndsWith(".gpx", StringComparison.InvariantCultureIgnoreCase) == true;

    static bool IsNotViewable(string? file) => !IsVideo(file) && !IsImage(file) && !IsPdf(file) && !IsTrack(file);

    static void ReplacePlaceHolder(nint parent, nint widget)
        => parent.PanedSetEndChild(widget);

    void SetImage()
    {
        mediaPlayer.FileName = null;
        if (!Visible)
            return;
        webview.Visible = false;
        trackviewer.Visible = false;
        imageContainer.Visible = true;

        using var pixbuf = new Pixbuf(fileName ?? "");
        pixbuf.ApplyEmbeddedOrientation();
        image.SetPixbuf(pixbuf);
    }
    
    void SetVideo()
    {
        image.SetFileName("");
        imageContainer.Visible = false;
        if (!Visible)
            return;
        webview.Visible = false;
        trackviewer.Visible = false;
        mediaPlayer.FileName = fileName;
    }

    void SetPdf()
    {
        image.SetFileName("");
        imageContainer.Visible = false;
        mediaPlayer.FileName = null;
        if (!Visible)
            return;
        trackviewer.Visible = false;
        webview.Visible = true;
        Gtk.BeginInvoke(200, () => webview.LoadUri($"file://{fileName ?? ""}"));
    }

    void SetTrack()
    {
        image.SetFileName("");
        imageContainer.Visible = false;
        mediaPlayer.FileName = null;
        if (!Visible)
            return;
        webview.Visible = false;
        trackviewer.Visible = true;
        trackviewer.GpxTrack = fileName;
    }

    void SetNothing()
    {
        image.SetFileName("");
        imageContainer.Visible = false;
        mediaPlayer.FileName = null;
        if (!Visible)
            return;
        webview.Visible = false;
        trackviewer.Visible = false;
    }

    [Widget]
    readonly Grid imageContainer = null!;
    
    [Widget]
    readonly Picture image = null!;

    [Widget]
    readonly LocationViewer location = null!;

    [Widget]
    readonly MediaPlayer mediaPlayer = null!;

    [Widget]
    readonly WebView webview = null!;

    [Widget]
    readonly TrackViewer trackviewer = null!;

    readonly IDisposable imageObserver;
    readonly IDisposable videoObserver;
    readonly IDisposable pdfObserver;
    readonly IDisposable trackObserver;
    readonly IDisposable noObserver;

    string? fileName;
}