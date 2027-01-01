using System.Runtime.InteropServices;

namespace PomoBar.Wpf;

// Native declarations mirror Windows headers; pointer-sized fields stay pointer-sized on x64.
internal static class AppBarNative
{
    internal const uint New = 0, Remove = 1, QueryPos = 2, SetPos = 3,
        GetState = 4, GetTaskbarPos = 5, Activate = 6, WindowPosChanged = 9;
    internal const uint Bottom = 3;
    internal const uint NoSize = 1, NoMove = 2, NoActivate = 0x10;
    internal static readonly nint Topmost = -1, BottomWindow = 1;

    [StructLayout(LayoutKind.Sequential)]
    internal struct Rect
    {
        public int Left, Top, Right, Bottom;
        public readonly int Width => Right - Left;
        public readonly int Height => Bottom - Top;
        public override readonly string ToString() => $"{Left},{Top}–{Right},{Bottom}";
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct Point { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    internal struct WindowPosition
    {
        public nint Window, After;
        public int X, Y, Width, Height;
        public uint Flags;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct AppBarData
    {
        public uint Size;
        public nint Window;
        public uint CallbackMessage, Edge;
        public Rect Bounds;
        public nint Parameter;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct MonitorInfo
    {
        public uint Size;
        public Rect Monitor, Work;
        public uint Flags;
    }

    // Register/negotiate/release a desktop reservation. Return meaning depends on the message.
    [DllImport("shell32.dll")]
    internal static extern nuint SHAppBarMessage(uint message, ref AppBarData data);

    // Allocate message IDs that don't collide with other applications' messages.
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern uint RegisterWindowMessage(string name);

    // Point (0,0), with DEFAULTTOPRIMARY, identifies the current primary monitor.
    [DllImport("user32.dll")]
    internal static extern nint MonitorFromPoint(Point point, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);

    [DllImport("user32.dll")]
    internal static extern uint GetDpiForWindow(nint window);

    // Move/size in physical pixels without stealing keyboard focus.
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetWindowPos(nint window, nint after, int x, int y,
        int width, int height, uint flags);

    // Read actual native bounds for verification and unchanged-position detection.
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool GetWindowRect(nint window, out Rect bounds);

    // Hide temporarily during the shell's cascade/tile arrangement, without unregistering.
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool ShowWindow(nint window, int command);

    internal static AppBarData Data(nint window = 0) => new()
    {
        Size = (uint)Marshal.SizeOf<AppBarData>(), Window = window
    };

    internal static MonitorInfo PrimaryMonitor()
    {
        var info = new MonitorInfo { Size = (uint)Marshal.SizeOf<MonitorInfo>() };
        if (!GetMonitorInfo(MonitorFromPoint(default, 1), ref info))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        return info;
    }
}
