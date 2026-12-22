using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;

namespace NeonSwarm;

// [snippet:HighScores]
public class HighScore
{
    public int Score { get; set; }
    public int Wave { get; set; }
    public DateTime Date { get; set; }
}

/// <summary>The best scores, best first, saved as JSON.</summary>
public class HighScoreTable
{
    public const int MaxEntries = 5;

    public List<HighScore> Entries { get; set; } = new();

    [JsonIgnore]                              // worked out, not saved
    public int Best => Entries.Count > 0 ? Entries[0].Score : 0;

    /// <summary>Where the file goes. Tests can point this somewhere else.</summary>
    public static string Folder { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NeonSwarm");

    private static string FilePath => Path.Combine(Folder, "highscores.json");

    /// <summary>
    /// Adds a score if it's good enough for the table. Returns its place, 0 for
    /// the best, or -1 if it didn't make it.
    /// </summary>
    public int Add(int score, int wave, DateTime date)
    {
        if (score <= 0)
            return -1;
        int place = 0;
        while (place < Entries.Count && Entries[place].Score >= score)
            place++;
        if (place >= MaxEntries)
            return -1;
        Entries.Insert(place,
            new HighScore { Score = score, Wave = wave, Date = date });
        if (Entries.Count > MaxEntries)
            Entries.RemoveAt(Entries.Count - 1);
        return place;
    }

    public static HighScoreTable Load()
    {
        HighScoreTable table = JsonFile.Read(FilePath, NeonJson.Default.HighScoreTable)
            ?? new HighScoreTable();
        // The file may have been edited by hand: make sure it's in order.
        table.Entries ??= new List<HighScore>();
        table.Entries.Sort((a, b) => b.Score.CompareTo(a.Score));
        if (table.Entries.Count > MaxEntries)
            table.Entries.RemoveRange(MaxEntries, table.Entries.Count - MaxEntries);
        return table;
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            JsonFile.Write(FilePath, this, NeonJson.Default.HighScoreTable);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Losing a high score is sad, but not worth crashing the game for.
            Console.WriteLine($"Couldn't save the high scores: {e.Message}");
        }
    }
}

/// <summary>The JSON source generator writes the code to read and write it.</summary>
[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(HighScoreTable))]
internal partial class NeonJson : JsonSerializerContext { }
// [/snippet:HighScores]
