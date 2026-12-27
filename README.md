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

Bei hin- und herschwenken wenn der Mediaplayer aktive war

```
Wenn Extended Rename aktiv war und man zum root Ordner navigiert mit Enter
```
Unhandled exception. System.AggregateException: One or more errors occurred. (Cannot access a disposed object.
Dez 27 09:35:06 illmatic commander.desktop[26005]: Object name: 'Gtk4DotNet.SingleSelection'.) (Cannot access a disposed object.
Dez 27 09:35:06 illmatic commander.desktop[26005]: Object name: 'Gtk4DotNet.SingleSelection'.)
Dez 27 09:35:06 illmatic commander.desktop[26005]:  ---> System.ObjectDisposedException: Cannot access a disposed object.
Dez 27 09:35:06 illmatic commander.desktop[26005]: Object name: 'Gtk4DotNet.SingleSelection'.
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Runtime.InteropServices.SafeHandle.DangerousAddRef(Boolean& success)
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Runtime.ExceptionServices.InternalCalls.<RhpSfiNext>g____PInvoke|1_0(StackFrameIterator* __pThis_native, UInt32* __uExCollideClauseIdx_native, Boolean* __fUnwoundReversePInvoke_native, Boolean* __fIsExceptionIntercepted_native)
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at Gtk4DotNet.ListModel.GetItems[T]()+MoveNext()
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Linq.Enumerable.OfTypeIterator`1.ToArray()
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at ExtendedRename.SelectionChanged() in /mnt/Home/Projekte/gcommander/GCommander/Controller/ExtendedRename.cs:line 71
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at DirectorySorter.<SortOrderChanged>g__OnChanged|8_0()
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_0(Object state)
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at Gtk4DotNet.Internals.GtkSynchronizationContext.Post(SendOrPostCallback d, Object state)
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Threading.Tasks.Task.ThrowAsync(Exception exception, SynchronizationContext targetContext)
Dez 27 09:35:06 illmatic commander.desktop[26005]:    --- End of inner exception stack trace ---
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_1(Object state)
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Threading.ThreadPoolWorkQueue.Dispatch()
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Threading.PortableThreadPool.WorkerThread.WorkerThreadStart()
Dez 27 09:35:06 illmatic commander.desktop[26005]:    at System.Threading.Thread.StartCallback()
```


malloc(): unaligned tcache chunk detected
```

Okt 20 21:41:28 illmatic commander.desktop[45642]: Unhandled exception. System.AggregateException: One or more errors occurred. (Cannot access a disposed object.
Okt 20 21:41:28 illmatic commander.desktop[45642]: Object name: 'Gtk4DotNet.SingleSelection'.) (Cannot access a disposed object.
Okt 20 21:41:28 illmatic commander.desktop[45642]: Object name: 'Gtk4DotNet.SingleSelection'.)
Okt 20 21:41:28 illmatic commander.desktop[45642]:  ---> System.ObjectDisposedException: Cannot access a disposed object.
Okt 20 21:41:28 illmatic commander.desktop[45642]: Object name: 'Gtk4DotNet.SingleSelection'.
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Runtime.InteropServices.SafeHandle.DangerousAddRef(Boolean& success)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Runtime.ExceptionServices.InternalCalls.<RhpSfiNext>g____PInvoke|1_0(StackFrameIterator* __pThis_native, UInt32* __uExCollideClauseIdx_native, Boolean* __fUnwoundReversePInvoke_native, Boolean* __fIsExceptionIntercepted_native)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at Gtk4DotNet.ListModel.GetItems[T]()+MoveNext()
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Linq.Enumerable.SelectIterator[TSource,TResult](IEnumerable`1 source, Func`3 selector)+MoveNext()
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Linq.Enumerable.TryGetFirst[TSource](IEnumerable`1 source, Func`2 predicate, Boolean& found)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Linq.Enumerable.FirstOrDefault[TSource](IEnumerable`1 source, Func`2 predicate)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at RootController.Refresh() in /mnt/Home/Projekte/gcommander/GCommander/Controller/RootController.cs:line 219
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_0(Object state)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at Gtk4DotNet.Internals.GtkSynchronizationContext.Post(SendOrPostCallback d, Object state)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Threading.Tasks.Task.ThrowAsync(Exception exception, SynchronizationContext targetContext)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    --- End of inner exception stack trace ---
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_1(Object state)
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Threading.ThreadPoolWorkQueue.Dispatch()
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Threading.PortableThreadPool.WorkerThread.WorkerThreadStart()
Okt 20 21:41:28 illmatic commander.desktop[45642]:    at System.Threading.Thread.StartCallback()
uwe@illmatic:~/Dokumente/Entwicklung/Webkit$ 
```