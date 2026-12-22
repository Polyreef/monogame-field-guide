using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using InputChapter;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Saving;

// [snippet:SaveData]
/// <summary>
/// Everything needed to continue a game. Plain data: no textures, no logic.
/// </summary>
public class SaveData
{
    public int Version { get; set; } = SaveSystem.CurrentVersion;
    public int Level { get; set; } = 1;
    public int Score { get; set; }
    public int Lives { get; set; } = 3;
    public Vector2 Checkpoint { get; set; }
    public Difficulty Difficulty { get; set; } = Difficulty.Normal;
    public List<string> UnlockedSkins { get; set; } = new() { "Blue" };
    public Dictionary<string, int> BestTimes { get; set; } = new();  // milliseconds
}

public enum Difficulty { Easy, Normal, Hard }
// [/snippet:SaveData]

// [snippet:Settings]
/// <summary>The player's options. Saved separately from progress.</summary>
public class Settings
{
    public float MusicVolume { get; set; } = 0.6f;
    public float SoundVolume { get; set; } = 0.8f;
    public bool Fullscreen { get; set; }
    public float ShakeStrength { get; set; } = 1f;
    // The keys for each action, from the Controls class of the Input chapter.
    public Dictionary<GameAction, List<Keys>> KeyMap { get; set; } =
        Controls.DefaultKeys();
}
// [/snippet:Settings]

// [snippet:Context]
// At build time, the source generator writes the code that reads and writes
// these types. It's fast, and it works with trimming and ahead-of-time
// compilation, which some platforms require.
[JsonSourceGenerationOptions(WriteIndented = true, UseStringEnumConverter = true,
    Converters = new[] { typeof(Vector2Converter) })]
[JsonSerializable(typeof(SaveData))]
[JsonSerializable(typeof(Settings))]
public partial class GameJsonContext : JsonSerializerContext
{
}
// [/snippet:Context]

// [snippet:Vector2Converter]
/// <summary>Saves a Vector2 as [x, y]. Without it, a Vector2 is saved as {}.</summary>
public class Vector2Converter : JsonConverter<Vector2>
{
    public override Vector2 Read(ref Utf8JsonReader reader, Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("A Vector2 must be written as [x, y].");
        reader.Read();
        float x = reader.GetSingle();
        reader.Read();
        float y = reader.GetSingle();
        reader.Read();
        if (reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException("A Vector2 must be written as [x, y].");
        return new Vector2(x, y);
    }

    public override void Write(Utf8JsonWriter writer, Vector2 value,
        JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.X);
        writer.WriteNumberValue(value.Y);
        writer.WriteEndArray();
    }
}
// [/snippet:Vector2Converter]
