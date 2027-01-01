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

// TODO path input show current path via event
// TODO path input root not working
// TODO selection
// TODO refresh
// TODO refresh when hidden
// TODO History
// TODO sorting from webview
// TODO root changes
// TODO directory changes
// TODO dark mode
// TODO viewer
