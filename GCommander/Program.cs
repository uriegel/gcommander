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

// TODO save last path
// TODO exif
// TODO refresh
// TODO refresh when hidden
// TODO sorting from webview
// TODO Status bar 
// TODO Status bar adapted to focused view
// TODO root changes
// TODO directory changes
// TODO dark mode
