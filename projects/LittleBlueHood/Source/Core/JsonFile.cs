// Copied from the Saving chapter of the MonoGame Field Guide.
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace LittleBlueHood;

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
