// Runtime content loading for the content pipeline chapter.
using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace ContentPipeline;

public class ContentGame : Game
{
    private readonly GraphicsDeviceManager _graphics;

    // [snippet:Fields]
    private Texture2D _player;
    private SpriteFont _hudFont;
    private SoundEffect _jump;
    private Song _music;
    // [/snippet:Fields]

    public ContentGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Load]
    protected override void LoadContent()
    {
        // Names are relative to Content/, use forward slashes and have no extension.
        _player = Content.Load<Texture2D>("Sprites/player");
        _hudFont = Content.Load<SpriteFont>("Fonts/Hud");
        _jump = Content.Load<SoundEffect>("Sounds/jump");
        _music = Content.Load<Song>("Music/theme");
    }
    // [/snippet:Load]

    // [snippet:LevelContent]
    private ContentManager _levelContent;

    private void LoadLevel(int number)
    {
        // Throw away everything the previous level loaded...
        _levelContent?.Unload();

        // ...and load this level's assets into a manager of their own.
        _levelContent ??= new ContentManager(Services, "Content");
        Texture2D background = _levelContent.Load<Texture2D>($"Levels/{number}/background");
    }
    // [/snippet:LevelContent]

    // [snippet:Json]
    public record LevelData(string Name, int Enemies, float TimeLimit);

    private LevelData LoadLevelData(string name)
    {
        // TitleContainer.OpenStream finds files relative to the game's folder,
        // whatever the current working directory is, on every platform.
        using Stream stream = TitleContainer.OpenStream($"Content/Data/{name}.json");
        return JsonSerializer.Deserialize<LevelData>(stream);
    }
    // [/snippet:Json]

    // [snippet:FromStream]
    private Texture2D LoadModImage(string path)
    {
        // Loading a PNG directly, without the pipeline (user-made levels, mods, screenshots).
        // Premultiply it so it blends like pipeline-built textures.
        using FileStream stream = File.OpenRead(path);
        return Texture2D.FromStream(GraphicsDevice, stream,
            DefaultColorProcessors.PremultiplyAlpha);
    }
    // [/snippet:FromStream]

    private void UnloadExamples()
    {
        // [snippet:Unload]
        Content.UnloadAsset("Sprites/player");   // dispose one asset
        Content.Unload();                         // dispose everything this manager loaded
        // [/snippet:Unload]
    }
}
