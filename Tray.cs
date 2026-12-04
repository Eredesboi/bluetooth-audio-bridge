using System.ComponentModel;
using System.Windows;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace BluetoothAudioBridge;

/// <summary>Notification-area icon: closing the window hides it, the app keeps running here.</summary>
public sealed class Tray : IDisposable
{
    readonly Window _win;
    readonly Forms.NotifyIcon _icon;
    bool _quit;

    public Tray(Window win, Action reconnect)
    {
        _win = win;
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Open", null, (_, _) => Show());
        menu.Items.Add("Reconnect", null, (_, _) => reconnect());
        menu.Items.Add("Quit", null, (_, _) => Quit());
        _icon = new Forms.NotifyIcon { Icon = MakeIcon(), Text = "Bluetooth Audio Bridge", ContextMenuStrip = menu, Visible = true };
        _icon.MouseClick += (_, e) => { if (e.Button == Forms.MouseButtons.Left) Show(); };

        win.Closing += OnClosing;
        Application.Current.SessionEnding += (_, _) => _quit = true; // let Windows shut down
    }

    public void SetText(string s)
    {
        var t = "Bluetooth Audio Bridge — " + s; // tooltip is limited to 63 characters
        _icon.Text = t.Length > 63 ? t[..63] : t;
    }

    public void Show()
    {
        _win.Show();
        if (_win.WindowState == WindowState.Minimized) _win.WindowState = WindowState.Normal;
        _win.Activate();
    }

    void Quit() { _quit = true; _win.Close(); Application.Current.Shutdown(); }

    void OnClosing(object? s, CancelEventArgs e)
    {
        if (_quit) return;
        e.Cancel = true;
        _win.Hide(); // silent: no balloon, the tray icon is the only trace
    }

    // The app icon (app.ico, embedded), picked at the size the tray needs.
    static Drawing.Icon MakeIcon() =>
        new(Application.GetResourceStream(new Uri("app.ico", UriKind.Relative)).Stream, Forms.SystemInformation.SmallIconSize);

    public void Dispose() { _icon.Visible = false; _icon.Dispose(); }
}
