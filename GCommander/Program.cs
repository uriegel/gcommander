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

// TODO Automatically build ts debug release
// TODO Initial focus
// TODO tab control
// TODO file icons
// TODO sorting
// TODO hidden
// TODO Status bar
// TODO root changes
// TODO dark mode
