using System.IO;
using Microsoft.Win32;

namespace PomoBar.Wpf;

internal static class StartupRegistration
{
    private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    internal static string Command()
    {
        string executable = Path.Combine(AppContext.BaseDirectory, "PomoBar.Wpf.exe");
        if (!File.Exists(executable)) throw new IOException("Build the PomoBar executable before enabling startup.");
        string command = $"\"{executable}\"";
        if (command.Length > 260) throw new IOException("The application path is too long for Windows startup.");
        return command;
    }
    internal static void Set(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(KeyPath, writable: true);
        if (enabled) key.SetValue("PomoBar", Command(), RegistryValueKind.String);
        else key.DeleteValue("PomoBar", throwOnMissingValue: false);
    }
}
