using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Saving;

// [snippet:JsonFile]
/// <summary>Reads and writes JSON files safely.</summary>
public static class JsonFile
{
    public static void Write<T>(string path, T value, JsonTypeInfo<T> type)
    {
        // Write the new file under a temporary name, then swap it in. If the
        // game crashes or the power fails while writing, the old file is intact.
        string temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(value, type));
        if (File.Exists(path))
            File.Copy(path, path + ".bak", overwrite: true);  // keep the previous one
        File.Move(temp, path, overwrite: true);
    }

    /// <summary>
    /// The file's contents, or the backup's if the file is damaged, or the
    /// default (null for classes) if neither can be read.
    /// </summary>
    public static T Read<T>(string path, JsonTypeInfo<T> type)
    {
        foreach (string candidate in new[] { path, path + ".bak" })
        {
            if (!File.Exists(candidate))
                continue;
            try
            {
                return JsonSerializer.Deserialize(File.ReadAllText(candidate), type);
            }
            catch (JsonException e)
            {
                Console.WriteLine($"Couldn't read {candidate}: {e.Message}");
            }
        }
        return default;
    }
}
// [/snippet:JsonFile]

// [snippet:SaveSystem]
public static class SaveSystem
{
    public const int CurrentVersion = 2;

    /// <summary>Where the game keeps its files. Use your game's name.</summary>
    public static string Folder { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PixelQuest");

    private static string SavePath => Path.Combine(Folder, "save.json");
    private static string SettingsPath => Path.Combine(Folder, "settings.json");

    public static void Save(SaveData data)
    {
        Directory.CreateDirectory(Folder);
        data.Version = CurrentVersion;
        JsonFile.Write(SavePath, data, GameJsonContext.Default.SaveData);
    }

    /// <summary>The saved game, or null if there's none: a new player.</summary>
    public static SaveData Load()
    {
        SaveData data = JsonFile.Read(SavePath, GameJsonContext.Default.SaveData);
        return data == null ? null : Upgrade(data);
    }

    public static void SaveSettings(Settings settings)
    {
        Directory.CreateDirectory(Folder);
        JsonFile.Write(SettingsPath, settings, GameJsonContext.Default.Settings);
    }

    public static Settings LoadSettings() =>
        JsonFile.Read(SettingsPath, GameJsonContext.Default.Settings) ?? new Settings();

    // Saves from older versions of the game are brought up to date, one step
    // at a time, so a version 1 save still loads in version 5.
    private static SaveData Upgrade(SaveData data)
    {
        if (data.Version < 2)
        {
            // Version 1 stored best times in seconds; version 2 uses milliseconds.
            foreach (string level in data.BestTimes.Keys.ToList())
                data.BestTimes[level] *= 1000;
        }
        data.Version = CurrentVersion;
        return data;
    }
}
// [/snippet:SaveSystem]
