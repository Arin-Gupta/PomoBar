using System.Windows.Forms;

namespace PomoBar.Wpf;

internal static class DisplayCatalog
{
    internal sealed record Choice(string DeviceName, bool Primary);
    internal static Screen[] All() => Screen.AllScreens.OrderByDescending(s => s.Primary)
        .ThenBy(s => s.DeviceName, StringComparer.Ordinal).ToArray();

    internal static string[] Select(AppSettings settings)
    {
        return Select(settings, All().Select(s => new Choice(s.DeviceName, s.Primary)).ToArray());
    }

    internal static string[] Select(AppSettings settings, Choice[] all)
    {
        if (all.Length == 0) throw new InvalidOperationException("Windows reported no available displays.");
        var primary = all.First(s => s.Primary);
        // An explicitly selected but disconnected display must not select an
        // unintended screen. With no saved choice, use the first available secondary.
        var secondary = string.IsNullOrEmpty(settings.SecondaryDevice)
            ? all.FirstOrDefault(s => !s.Primary)
            : all.FirstOrDefault(s => !s.Primary && s.DeviceName == settings.SecondaryDevice);
        return settings.Displays switch
        {
            DisplayMode.Secondary => new[] { (secondary ?? primary).DeviceName },
            DisplayMode.Both => new[] { primary, secondary }.Where(s => s is not null).Select(s => s!.DeviceName).ToArray(),
            _ => new[] { primary.DeviceName }
        };
    }

    internal static AppBarNative.Rect Bounds(string? device)
    {
        var bounds = (All().FirstOrDefault(s => s.DeviceName == device) ?? All().First(s => s.Primary)).Bounds;
        return new() { Left = bounds.Left, Top = bounds.Top, Right = bounds.Right, Bottom = bounds.Bottom };
    }

    internal static string Signature(AppSettings settings) => string.Join(";", Select(settings)
        .Select(d => d + ":" + Bounds(d)));
}
