# GCommander

## Desktop entry

```
[Desktop Entry]
Name=Commander
Exec=/mnt/Home/Projekte/gcommander/GCommander/bin/Release/net10.0/publish/GCommander %U
Terminal=false
Type=Application
Icon=/mnt/Home/Projekte/gcommander/256x256.png
StartupWMClass=de.uriegel.gcommander
Comment=A Norton Commander clone based on Gtk4 and .NET
Categories=Utility;
```

### Crash
```
journalctl --user -b | grep -i commander.desktop
```

