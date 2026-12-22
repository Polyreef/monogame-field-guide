using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace NeonSwarm;

// [snippet:Settings]
/// <summary>The player's options, saved as JSON.</summary>
public class Settings
{
    private const string FileName = "settings.json";

    public float MusicVolume { get; set; } = 0.5f;
    public float EffectsVolume { get; set; } = 1f;
    public float ShakeStrength { get; set; } = 1f;
    public bool Fullscreen { get; set; }
    public Dictionary<GameAction, List<Keys>> KeyMap { get; set; } =
        Controls.DefaultKeys();

    public static Settings Load() =>
        SaveFolder.Load(FileName, SaveJson.Default.Settings);

    public void Save() => SaveFolder.Save(FileName, this, SaveJson.Default.Settings);
}
// [/snippet:Settings]
