using System.IO;
using PomoBar.Wpf;

internal static class SettingsChecks
{
    internal static void Run(Action<bool, string> check)
    {
        string directory = Path.GetFullPath(Path.Combine("artifacts", "settings-checks", Guid.NewGuid().ToString("N")));
        string path = Path.Combine(directory, "settings.json");
        var store = new SettingsStore(path);
        var defaults = new AppSettings();
        defaults.Validate();
        check(store.Load() == new SettingsLoadResult(defaults, null) && !File.Exists(path),
            "missing settings use defaults without writing");
        var edited = defaults with
        {
            Height = 50, Port = 1414, Edge = DockEdge.Top, ShowTime = false,
            Shrink = false, HideWhenDisconnected = true, WorkColour = "#123aBC"
        };
        store.Save(edited);
        check(store.Load() == new SettingsLoadResult(edited, null), "settings persist through JSON round-trip");
        string saved = File.ReadAllText(path);
        foreach (var bad in new[]
        {
            edited with { Height = 4 }, edited with { Height = 51 }, edited with { Port = 0 },
            edited with { Port = 65536 }, edited with { Edge = (DockEdge)100 },
            edited with { WorkColour = "red" }, edited with { BackgroundColour = "#GG0000" },
            edited with { ShortBreakColour = null! }, edited with { Version = 2 }
        })
        {
            bool rejected = false;
            try { store.Save(bad); } catch (InvalidDataException) { rejected = true; }
            check(rejected && File.ReadAllText(path) == saved, "invalid edit preserves saved settings");
        }
        foreach (string corrupt in new[]
        {
            "bad json", "null", "{\"Height\":0}", "{\"Port\":-1}",
            "{\"Edge\":\"Left\"}", "{\"Edge\":1}", "{\"ShowTime\":\"yes\"}",
            "{\"Version\":2}", new string(' ', 65537)
        })
        {
            File.WriteAllText(path, corrupt);
            var loaded = store.Load();
            check(loaded.Settings == defaults && loaded.Warning is not null && File.ReadAllText(path) == corrupt,
                "invalid file falls back with warning and remains untouched");
        }
        File.WriteAllText(path, "{}");
        check(store.Load().Settings == defaults && store.Load().Warning is null, "missing properties keep defaults");
        store.Save(defaults with { Height = 5, Port = 1 });
        check(store.Load().Settings.Height == 5, "lower boundary values accepted");
        store.Save(defaults with { Height = 50, Port = 65535 });
        check(store.Load().Settings.Port == 65535, "upper boundary values accepted");
        check(Directory.GetFiles(directory, "*.tmp").Length == 0, "successful saves leave no temporary files");
        store.Save(defaults);
        check(store.Load().Settings == defaults, "restore defaults round-trip");
        bool oversizedRejected = false;
        try { store.Save(defaults with { SecondaryDevice = new string('x', 65537) }); }
        catch (InvalidDataException) { oversizedRejected = true; }
        check(oversizedRejected && store.Load().Settings == defaults,
            "oversized save cannot replace readable settings");
        check(Directory.GetFiles(directory, "*.tmp").Length == 0,
            "failed oversized save cleans temporary file");
        Console.WriteLine("Settings check artifacts: " + directory);
    }
}
