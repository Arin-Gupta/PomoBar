using System.IO;

namespace PomoBar.Wpf;

public enum DockEdge { Bottom, Top }
public enum DisplayMode { Primary, Secondary, Both }

// A record is a small data object. 'with' can create an edited copy without changing the original.
public sealed record AppSettings
{
    public int Version { get; init; } = 1;
    public int Height { get; init; } = 18;
    public string WorkColour { get; init; } = PomotroidPalette.Work;
    public string ShortBreakColour { get; init; } = PomotroidPalette.ShortBreak;
    public string LongBreakColour { get; init; } = PomotroidPalette.LongBreak;
    public string BackgroundColour { get; init; } = PomotroidPalette.Background;
    public bool ShowTime { get; init; } = true;
    public bool Shrink { get; init; } = true;
    public DockEdge Edge { get; init; } = DockEdge.Bottom;
    public int Port { get; init; } = 1314;
    public bool HideWhenDisconnected { get; init; }
    public bool LaunchAtStartup { get; init; }
    public bool FollowPomotroid { get; init; } = true;
    public DisplayMode Displays { get; init; }
    public string? SecondaryDevice { get; init; }

    public void Validate()
    {
        if (Version != 1) throw new InvalidDataException("Unsupported settings version. This file has been left unchanged.");
        if (Height is < 5 or > 50) throw new InvalidDataException("Bar height must be between 5 and 50.");
        if (Port is < 1 or > 65535) throw new InvalidDataException("WebSocket port must be between 1 and 65535.");
        if (!Enum.IsDefined(Edge)) throw new InvalidDataException("Docking edge must be Top or Bottom.");
        if (!Enum.IsDefined(Displays)) throw new InvalidDataException("Choose primary, secondary, or both displays.");
        foreach (string? colour in new[] { WorkColour, ShortBreakColour, LongBreakColour, BackgroundColour })
            if (colour is null || colour.Length != 7 || colour[0] != '#' ||
                colour.AsSpan(1).ContainsAnyExcept("0123456789abcdefABCDEF"))
                throw new InvalidDataException("Colours must use six hexadecimal digits, for example #FF4E4D.");
    }
}
