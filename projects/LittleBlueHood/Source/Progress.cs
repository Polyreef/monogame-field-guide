using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;

namespace LittleBlueHood;

// [snippet:Progress]
/// <summary>The best results in a level.</summary>
public class LevelResult
{
    public float Time { get; set; }           // seconds
    public int Coins { get; set; }
}

/// <summary>What the player has achieved so far, saved as JSON.</summary>
public class Progress
{
    /// <summary>Results by the name of the level's file.</summary>
    public Dictionary<string, LevelResult> Levels { get; set; } = new();

    public LevelResult ResultOf(int level) =>
        Levels.GetValueOrDefault(Assets.LevelNames[level]);

    /// <summary>The first level is open. The others wait for the one before.</summary>
    public bool IsOpen(int level) => level == 0 || ResultOf(level - 1) != null;

    /// <summary>
    /// Keeps the best time and the most coins, which can be from different games.
    /// </summary>
    public void Add(int level, float time, int coins)
    {
        LevelResult before = ResultOf(level);
        Levels[Assets.LevelNames[level]] = new LevelResult
        {
            Time = MathF.Min(time, before?.Time ?? float.MaxValue),
            Coins = Math.Max(coins, before?.Coins ?? 0),
        };
        Save();
    }
    // [/snippet:Progress]

    // [snippet:ProgressFile]
    /// <summary>Tests can point this somewhere else.</summary>
    public static string Folder { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LittleBlueHood");

    private static string FilePath => Path.Combine(Folder, "progress.json");

    public static Progress Load() =>
        JsonFile.Read(FilePath, ProgressJson.Default.Progress) ?? new Progress();

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            JsonFile.Write(FilePath, this, ProgressJson.Default.Progress);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Couldn't save the progress: {e.Message}");
        }
    }
    // [/snippet:ProgressFile]
// [snippet:Progress]
}
// [/snippet:Progress]

// [snippet:ProgressJson]
/// <summary>The JSON source generator writes the code that reads the file.</summary>
[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Progress))]
internal partial class ProgressJson : JsonSerializerContext { }
// [/snippet:ProgressJson]
