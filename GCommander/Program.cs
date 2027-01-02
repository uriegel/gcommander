using Gtk4DotNet;

var server = HttpServer.New();
server.Start();

var app = new AdwApplication("de.uriegel.gcommander");
app.WithDiagnostics(false);
app.WithWebKit();
app.WebsiteFromResource = true;
app.WithSettings();
app.WithAdditionals();
app.OnActivate += () =>
    app.WindowFromBuilder("mainwindow", "window", p => new MainWindow(p))
        .Show();
app.Run();
server.Stop();

// TODO viewer: mp4
// TODO viewer: pdf
// TODO viewer: tracks
// TODO viewer: location
// TODO VolumeMonitor has to be disposed when closed
// TODO process item
// TODO open with
// TODO dark mode
// TODO Favorites
// TODO Remotes
// TODO File operations
// TODO Extended rename
// TODO DirectoryController: mount drive if necessary

// TODO error: change controller and get items has to be locked (get item "name": when root controller => change to directoryController -> exception)