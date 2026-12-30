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

// TODO sorting
// TODO refresh when hidden
// TODO save last path
// TODO Status bar 
// TODO Status bar adapted to focused view
// TODO root changes
// TODO dark mode
