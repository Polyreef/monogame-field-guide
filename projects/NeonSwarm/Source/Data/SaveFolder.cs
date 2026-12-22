using System;
using System.IO;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace NeonSwarm;

// [snippet:SaveFolder]
/// <summary>The folder with the game's saved files.</summary>
public static class SaveFolder
{
    /// <summary>Tests can point this somewhere else.</summary>
    public static string Location { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NeonSwarm");

    /// <summary>What's in a file, or a new object if there's nothing to read.</summary>
    public static T Load<T>(string name, JsonTypeInfo<T> type) where T : class, new() =>
        JsonFile.Read(Path.Combine(Location, name), type) ?? new T();

    public static void Save<T>(string name, T value, JsonTypeInfo<T> type)
    {
        try
        {
            Directory.CreateDirectory(Location);
            JsonFile.Write(Path.Combine(Location, name), value, type);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Losing a high score is sad, but not worth crashing the game for.
            Console.WriteLine($"Couldn't save {name}: {e.Message}");
        }
    }
}

/// <summary>The JSON source generator writes the code that reads these.</summary>
[JsonSourceGenerationOptions(WriteIndented = true, UseStringEnumConverter = true)]
[JsonSerializable(typeof(HighScoreTable))]
[JsonSerializable(typeof(Settings))]
internal partial class SaveJson : JsonSerializerContext { }
// [/snippet:SaveFolder]
