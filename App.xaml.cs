using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace BluetoothAudioBridge;

public partial class App : Application
{
    Mutex? _single;

    protected override void OnStartup(StartupEventArgs e)
    {
        // One instance only (a second one would fight for the same phone connection).
        _single = new Mutex(true, "BluetoothAudioBridge.SingleInstance", out var first);
        const string showEvent = "BluetoothAudioBridge.Show";
        if (!first)
        {
            // Launched again (taskbar, Start menu) while the first one sits in the tray: ask it to show its window.
            try { using var ev = EventWaitHandle.OpenExisting(showEvent); if (!e.Args.Contains("--minimized")) ev.Set(); } catch { }
            Shutdown();
            return;
        }
        var show = new EventWaitHandle(false, EventResetMode.AutoReset, showEvent);
        new Thread(() => { while (show.WaitOne()) Dispatcher.Invoke(() => (MainWindow as MainWindow)?.ShowFromTray()); }) { IsBackground = true }.Start();
        base.OnStartup(e);
        ApplyTheme();
        // Follow the Windows light/dark setting and accent color live.
        SystemEvents.UserPreferenceChanged += (_, _) => Dispatcher.Invoke(ApplyTheme);

        // Started by Windows at login (--minimized): never show the window, only the tray icon appears.
        var window = new MainWindow();
        MainWindow = window;
        if (!e.Args.Contains("--minimized")) window.Show();
    }

    void ApplyTheme()
    {
        var light = Registry.GetValue(
            @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
            "AppsUseLightTheme", 0) is int v && v == 1;
        if (Environment.GetEnvironmentVariable("BAB_THEME") is string t) light = t == "light"; // test override
        Resources.MergedDictionaries[0] = new ResourceDictionary { Source = new Uri(light ? "Light.xaml" : "Dark.xaml", UriKind.Relative) };
        Resources["Accent"] = new SolidColorBrush(SystemParameters.WindowGlassColor);
    }
}
