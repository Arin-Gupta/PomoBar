using System.Windows.Media;

namespace PomoBar.Wpf;

// Pomotroid 1.7.1's default dark theme, not automatic tracking of custom themes.
public static class PomotroidPalette
{
    public const string Work = "#FF4E4D";
    public const string ShortBreak = "#05EC8C";
    public const string LongBreak = "#0BBDDB";
    public const string Background = "#2F384B";
    public const string Track = "#3D4457";
    public const string Foreground = "#F6F2EB";
    public const string Muted = "#C0C9DA";
    // x:Static supplies typed values directly; brush resources need Color rather than string.
    public static Color BackgroundColour => (Color)ColorConverter.ConvertFromString(Background);
    public static Color TrackColour => (Color)ColorConverter.ConvertFromString(Track);
    public static Color TextColour => (Color)ColorConverter.ConvertFromString(Foreground);
}
