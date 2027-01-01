using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using static PomoBar.Wpf.AppBarNative;
using Rect = PomoBar.Wpf.AppBarNative.Rect;

namespace PomoBar.Wpf;

// Placement is independent of timer state. This class must be used on the window's UI thread.
internal sealed class AppBarService : IDisposable
{
    internal const double HeightDip = 18;
    private readonly Window window;
    private readonly Action<Exception> onFailure;
    private readonly HwndSource source;
    private readonly nint handle;
    private readonly uint callback, taskbarCreated;
    private bool registered, disposed, positioning, updateQueued, fullscreen;
    private Rect? reserved;

    internal Rect? ReservedBounds => reserved;
    internal bool IsRegistered => registered;

    internal AppBarService(Window window, Action<Exception> onFailure)
    {
        this.window = window;
        this.onFailure = onFailure;
        handle = new WindowInteropHelper(window).EnsureHandle();
        source = HwndSource.FromHwnd(handle) ?? throw new InvalidOperationException("No native window source.");
        callback = RegisterWindowMessage("PomoBar.AppBar.Callback.v1");
        taskbarCreated = RegisterWindowMessage("TaskbarCreated");
        if (callback == 0 || taskbarCreated == 0) throw new Win32Exception(Marshal.GetLastWin32Error());
        source.AddHook(WindowMessage);
    }

    internal void Start()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        try
        {
            ValidateTaskbar();
            if (!registered)
            {
                var data = Data(handle);
                data.CallbackMessage = callback;
                if (SHAppBarMessage(New, ref data) == 0)
                    throw new InvalidOperationException("Windows refused to register PomoBar's desktop strip.");
                registered = true;
            }
            Position();
        }
        catch { Dispose(); throw; }
    }

    private static void ValidateTaskbar()
    {
        var taskbar = Data();
        if (SHAppBarMessage(GetTaskbarPos, ref taskbar) == 0 || taskbar.Edge != Bottom)
            throw new InvalidOperationException("This version requires a bottom taskbar on the primary monitor.");
        if ((SHAppBarMessage(GetState, ref taskbar) & 1) != 0)
            throw new InvalidOperationException("Taskbar auto-hide is not supported yet. Disable auto-hide to use this version of PomoBar.");
    }

    internal static int HeightPixels(uint dpi) => Math.Max(1,
        (int)Math.Round(HeightDip * (dpi == 0 ? 96 : dpi) / 96, MidpointRounding.AwayFromZero));

    private void Position()
    {
        if (!registered || disposed || positioning) return;
        positioning = true;
        try
        {
            ValidateTaskbar();
            var data = Data(handle);
            data.Edge = Bottom;
            data.Bounds = PrimaryMonitor().Monitor;
            int height = HeightPixels(GetDpiForWindow(handle));
            data.Bounds.Top = data.Bounds.Bottom - height;
            SHAppBarMessage(QueryPos, ref data);
            data.Bounds.Top = data.Bounds.Bottom - height;
            if (data.Bounds.Width <= 0 || data.Bounds.Height <= 0)
                throw new InvalidOperationException("Windows returned no available desktop strip.");
            if (reserved is null || !reserved.Value.Equals(data.Bounds))
            {
                SHAppBarMessage(SetPos, ref data);
                reserved = data.Bounds; // Use the shell's final rectangle, not our proposed one.
            }
            var bounds = reserved.Value;
            if (!GetWindowRect(handle, out var actual) || !actual.Equals(bounds))
                if (!SetWindowPos(handle, fullscreen ? BottomWindow : Topmost,
                    bounds.Left, bounds.Top, bounds.Width, bounds.Height, NoActivate))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
        }
        finally { positioning = false; }
    }

    private void QueuePosition()
    {
        if (disposed || positioning || updateQueued) return;
        updateQueued = true;
        _ = window.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() =>
        {
            updateQueued = false;
            if (disposed) return;
            try { Position(); }
            catch (Exception error) { Dispose(); onFailure(error); }
        }));
    }

    private nint WindowMessage(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (disposed) return 0;
        // A desktop reservation must not leave an invisible hole when taskbar controls
        // try to minimize/maximize/move it. Explicit Exit still follows WM_CLOSE.
        if (message == 0x0112 && ((long)wParam & 0xFFF0) is 0xF000 or 0xF010 or 0xF020 or 0xF030)
        {
            handled = true;
            return 0;
        }
        if ((uint)message == taskbarCreated)
        {
            // Explorer lost its registration list. Register again without touching system settings.
            registered = false;
            reserved = null;
            _ = window.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (disposed) return;
                try { Start(); } catch (Exception error) { onFailure(error); }
            }));
        }
        else if ((uint)message == callback)
        {
            switch ((int)wParam)
            {
                case 0: case 1: QueuePosition(); break; // ABN_STATECHANGE, ABN_POSCHANGED
                case 2: // ABN_FULLSCREENAPP: yield to fullscreen, restore afterward.
                    fullscreen = lParam != 0;
                    SetWindowPos(handle, fullscreen ? BottomWindow : Topmost, 0, 0, 0, 0,
                        NoMove | NoSize | NoActivate);
                    break;
                case 3: ShowWindow(handle, lParam != 0 ? 0 : 4); break; // ABN_WINDOWARRANGE
            }
        }
        else if (message is 0x007E or 0x02E0 or 0x001A) // display, DPI, settings changed
            QueuePosition();
        else if (registered && message is 0x0006 or 0x0047) // activation / window moved
        {
            var data = Data(handle);
            data.Parameter = wParam;
            SHAppBarMessage(message == 0x0006 ? Activate : WindowPosChanged, ref data);
            if (message == 0x0047) QueuePosition();
        }
        else if (message == 0x0002) Dispose(); // WM_DESTROY fallback
        return 0; // Let WPF process DPI and all other ordinary window messages too.
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        if (registered)
        {
            var data = Data(handle);
            SHAppBarMessage(Remove, ref data);
            registered = false;
        }
        reserved = null;
        if (!source.IsDisposed) source.RemoveHook(WindowMessage);
    }
}
