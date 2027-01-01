using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PomoBar.Wpf;

public sealed record SettingsLoadResult(AppSettings Settings, string? Warning);

// Storage only: it neither changes the live bar nor enables Windows startup.
public sealed class SettingsStore
{
    private const int MaximumBytes = 64 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter<DockEdge>(allowIntegerValues: false),
            new JsonStringEnumConverter<DisplayMode>(allowIntegerValues: false) }
    };

    public string FilePath { get; }

    public SettingsStore(string? filePath = null)
    {
        FilePath = Path.GetFullPath(filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PomoBar", "settings.json"));
    }

    public SettingsLoadResult Load()
    {
        try
        {
            using var stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            // Bound the bytes read, including if another process changes the file size.
            byte[] bytes = new byte[MaximumBytes + 1];
            int count = stream.ReadAtLeast(bytes, bytes.Length, throwOnEndOfStream: false);
            if (count > MaximumBytes) throw new InvalidDataException("Settings exceed the 64 KB limit.");
            var settings = JsonSerializer.Deserialize<AppSettings>(bytes.AsSpan(0, count), JsonOptions)
                ?? throw new InvalidDataException("Settings cannot be null.");
            settings.Validate();
            return new(settings, null);
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return new(new AppSettings(), null); // First run: don't create or modify a file yet.
        }
        catch (Exception error) when (error is JsonException or InvalidDataException or IOException or UnauthorizedAccessException)
        {
            return new(new AppSettings(), $"Using default settings: {error.Message}");
        }
    }

    public void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.Validate(); // Reject invalid edits before touching the existing file.
        string folder = Path.GetDirectoryName(FilePath)!;
        Directory.CreateDirectory(folder);
        string temporary = Path.Combine(folder, $".settings-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, settings, JsonOptions);
                if (stream.Length > MaximumBytes)
                    throw new InvalidDataException("Settings exceed the 64 KB limit.");
                stream.Flush(flushToDisk: true);
            }
            // Replace only after the complete new file has been written in the same directory.
            File.Move(temporary, FilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
