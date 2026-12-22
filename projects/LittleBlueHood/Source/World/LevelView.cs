using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;
using MonoGame.Extended.Tilemaps.Rendering;
using AnimatedSprite = MonoGame.Aseprite.AnimatedSprite;

namespace LittleBlueHood;

// [snippet:LevelView]
/// <summary>Shows a part of a level, 320 x 180 pixels big, scaled to the window.</summary>
public class LevelView : IDisposable
{
    public const int Width = 320, Height = 180;

    private readonly LittleBlueHoodGame _game;
    private readonly Level _level;
    private readonly OrthographicCamera _camera;
    private readonly TilemapSpriteBatchRenderer _map = new()
    {
        BlendState = BlendState.AlphaBlend,   // for textures built by the pipeline
    };
    private readonly string[] _behind, _inFront;          // names of layers
    private readonly AnimatedSprite _coin, _flagDown, _flagUp;
    private float _time;

    public LevelView(LittleBlueHoodGame game, Level level)
    {
        _game = game;
        _level = level;

        // The virtual screen does the scaling, so the camera mustn't do it too.
        _camera = new OrthographicCamera(
            new FixedViewportAdapter(game.GraphicsDevice, Width, Height));

        // The objects stand between two groups of layers. In Tiled, drag a layer
        // above the Objects layer to put it in front of the hero.
        _map.LoadTilemap(level.Map);
        string[] names = level.Map.Layers.Select(layer => layer.Name).ToArray();
        int objects = Array.IndexOf(names, "Objects");
        _behind = names[..objects];
        _inFront = names[(objects + 1)..];

        _coin = game.Assets.Coin.CreateAnimatedSprite("Spin");
        _coin.Origin = new Vector2(4f, 4f);
        _flagDown = game.Assets.Flag.CreateAnimatedSprite("Down");
        _flagUp = game.Assets.Flag.CreateAnimatedSprite("Up");
        _flagDown.Origin = _flagUp.Origin = new Vector2(8f, 18f);
        _coin.Play();
        _flagUp.Play();
        SetUpLight();
    }
    // [/snippet:LevelView]

    // [snippet:LookAt]
    /// <summary>
    /// Points the camera at a place, but not beyond the level's edges. Returns the
    /// place that it really looks at.
    /// </summary>
    public Vector2 LookAt(Vector2 focus, Vector2 shake = default)
    {
        var half = new Vector2(Width / 2f, Height / 2f);
        focus = Vector2.Clamp(focus, half,
            _level.Map.WorldBounds.Size.ToVector2() - half);

        // Whole pixels only. The hero is drawn at a rounded position too. Rounding both
        // on their own makes the hero shiver while running, because the distance
        // between them jumps back and forth by a pixel. So round the distance.
        Vector2 hero = _level.Hero.Body.Position;
        _camera.LookAt(Vector2.Round(hero) + Vector2.Round(focus - hero)
            + Vector2.Round(shake));
        return focus;
    }
    // [/snippet:LookAt]

    // [snippet:ViewUpdate]
    public void Update(GameTime gameTime)
    {
        float dt = gameTime.GetElapsedSeconds();
        _time += dt;
        _map.Update(gameTime);                // tiles with an animation: the torches
        _coin.Update(gameTime);
        _flagUp.Update(gameTime);

        // Our own property for layers: clouds drift by themselves.
        foreach (TilemapLayer layer in _level.Map.Layers)
            layer.Offset += new Vector2(layer.Properties.GetFloat("Drift") * dt, 0f);
    }
    // [/snippet:ViewUpdate]

    // [snippet:ViewDraw]
    public void Draw(Effects effects)
    {
        SpriteBatch batch = _game.SpriteBatch;
        DrawLight(batch);                     // needs a render target of its own

        _game.Screen.BeginDraw();
        _map.DrawLayers(batch, _camera, _behind);

        Matrix view = _camera.GetViewMatrix();
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: view);
        foreach (Platform platform in _level.Platforms)
            platform.Draw(batch);
        foreach (Vector2 flag in _level.Checkpoints)
            (flag == _level.RespawnPoint ? _flagUp : _flagDown).Draw(batch, flag);
        foreach (Vector2 coin in _level.Coins)
            _coin.Draw(batch, coin);
        foreach (Slime slime in _level.Slimes)
            slime.Draw(batch);
        _level.Hero.Draw(batch);
        batch.End();

        effects?.Draw(batch, view);
        _map.DrawLayers(batch, _camera, _inFront);
        _light?.Apply(batch, new Rectangle(0, 0, Width, Height));
        _game.Screen.EndDraw(batch, SamplerState.PointClamp);
    }
    // [/snippet:ViewDraw]

    // [snippet:Light]
    private readonly List<Vector2> _torches = new();
    private LightMap _light;                  // null in levels that aren't dark

    private void SetUpLight()
    {
        Tilemap map = _level.Map;
        if (!map.Properties.TryGetValue("Darkness", out _))
            return;
        _light = new LightMap(_game.GraphicsDevice, Width, Height, _game.Assets.Glow)
        {
            Ambient = map.Properties.GetColor("Darkness"),
        };
        foreach (TilemapTileEntry entry in
                 map.Layers.GetLayer<TilemapTileLayer>("Background").GetTiles())
        {
            if (entry.Tile.GetTileData(map.Tilesets)?.Class == "Torch")
                _torches.Add(new Vector2(entry.X + 0.5f, entry.Y + 0.25f)
                    * LevelTiles.Size);
        }
    }

    private void DrawLight(SpriteBatch batch)
    {
        if (_light == null)
            return;
        _light.Lights.Clear();
        AddLight(_level.Hero.Body.Position - new Vector2(0f, 8f), 80f,
            new Color(150, 160, 200));
        for (int i = 0; i < _torches.Count; i++)
        {
            // Two waves that don't fit together look like a flame in the wind.
            float flicker = MathF.Sin(_time * 9f + i) + MathF.Sin(_time * 13.7f + i * 2f);
            AddLight(_torches[i], 74f + flicker * 2f, new Color(255, 170, 90));
        }
        foreach (Vector2 coin in _level.Coins)
            AddLight(coin, 18f, new Color(120, 100, 40));
        _light.Render(_game.GraphicsDevice, batch, _camera.GetViewMatrix());
    }

    private void AddLight(Vector2 position, float radius, Color color) =>
        _light.Lights.Add(new Light
            { Position = position, Radius = radius, Color = color });

    public void Dispose() => _light?.Dispose();
    // [/snippet:Light]
// [snippet:LevelView]
}
// [/snippet:LevelView]
