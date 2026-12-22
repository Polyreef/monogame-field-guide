// Pictures that come from the chapters' own games and classes, compiled from snippets/.
// Each one is a small Game of its own: many examples are complete games, and a Game can't
// run inside another. They reach private members by name, so the examples stay simple.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using FontStashSharp;
using FontStashSharp.RichText;
using GameFeel;
using Gum;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Particles;
using MonoGame.Extended.Tilemaps;
using MonoGame.Extended.Tilemaps.Rendering;
using MonoGame.Extended.ViewportAdapters;
using nkast.Aether.Physics2D.Dynamics;
using Text;
using BlendState = Microsoft.Xna.Framework.Graphics.BlendState;
using Button = Gum.Forms.Controls.Button;

namespace Screens;

public static class Pictures
{
    public static readonly string[] Names =
        { "text-effects", "particles", "ui", "tile-collision", "physics", "tuning" };

    public static Game Create(string name, string output) => name switch
    {
        "text-effects" => new TextPicture(output),
        "particles" => new ParticlePicture(output),
        "ui" => new UiPicture(output),
        "tile-collision" => new TilePicture(output),
        "physics" => new PhysicsPicture(output),
        "tuning" => new TuningPicture(output),
        _ => null,
    };

    public static readonly Color Paper = new(244, 246, 252);
    public static readonly Color Ink = new(27, 31, 58);
    public static readonly Color Night = new(15, 18, 32);

    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic;

    public static object Call<T>(this T target, string method, params object[] arguments) =>
        typeof(T).GetMethod(method, Private).Invoke(target, arguments);

    public static object Get<T>(this T target, string field) =>
        typeof(T).GetField(field, Private).GetValue(target);

    public static void Set<T>(this T target, string field, object value) =>
        typeof(T).GetField(field, Private).SetValue(target, value);

    /// <summary>A texture to draw into, which keeps its picture.</summary>
    public static RenderTarget2D Canvas(GraphicsDevice device, int width, int height) =>
        new(device, width, height, false, SurfaceFormat.Color, DepthFormat.Depth24Stencil8, 0,
            RenderTargetUsage.PreserveContents);

    /// <summary>Changes the window's size. Call it in the constructor.</summary>
    public static void Resize(Game game, int width, int height)
    {
        var graphics = (GraphicsDeviceManager)game.Services.GetService(typeof(IGraphicsDeviceManager));
        graphics.PreferredBackBufferWidth = width;
        graphics.PreferredBackBufferHeight = height;
    }

    public static GameTime Step(int frame) =>
        new(TimeSpan.FromSeconds(frame / 60.0), TimeSpan.FromSeconds(1 / 60.0));
}

/// <summary>
/// Saves a finished picture and ends the game. It waits a few frames first, because on
/// Vulkan the graphics card is still working on it.
/// </summary>
public class Saver
{
    private readonly string _output;
    private RenderTarget2D _picture;
    private int _frames;

    public Saver(string output) => _output = output;

    public void Take(RenderTarget2D picture) => _picture = picture;

    /// <summary>Call this in every frame.</summary>
    public void Update(Game game)
    {
        if (_picture == null || ++_frames < 5)
            return;
        using (FileStream file = File.Create(_output))
            _picture.SaveAsPng(file, _picture.Width, _picture.Height);
        Console.WriteLine($"saved {_output} ({_picture.Width}x{_picture.Height})");
        game.Exit();
        _picture = null;
    }
}

/// <summary>The starter pack's first level, for the pictures that need a game world.</summary>
public class Level
{
    private readonly TilemapSpriteBatchRenderer _renderer = new() { BlendState = BlendState.AlphaBlend };
    private readonly Texture2D _coin, _slime, _hero, _heroJump;

    public Level(Game game)
    {
        Map = game.Content.Load<Tilemap>("Maps/level1");
        _renderer.LoadTilemap(Map);
        _coin = game.Content.Load<Texture2D>("Sprites/coin");
        _slime = game.Content.Load<Texture2D>("Sprites/slime");
        _hero = game.Content.Load<Texture2D>("Sprites/hero");
        _heroJump = game.Content.Load<Texture2D>("Sprites/hero-jump");
    }

    public Tilemap Map { get; }

    /// <summary>The map and its coins, a slime if there is one, and the hero (at the feet).</summary>
    public void Draw(SpriteBatch batch, OrthographicCamera camera, Vector2 hero, bool jumping, Vector2? slime = null)
    {
        _renderer.Draw(batch, camera);
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: camera.GetViewMatrix());
        foreach (TilemapObject thing in Map.Layers.GetLayer<TilemapObjectLayer>("Objects").Objects)
        {
            if (thing.Class == "Coin")
                batch.Draw(_coin, thing.Position, new Rectangle(0, 0, 8, 8), Color.White, 0f, new Vector2(4), 1f, SpriteEffects.None, 0f);
        }
        if (slime is Vector2 at)
            batch.Draw(_slime, at, new Rectangle(0, 0, 16, 12), Color.White, 0f, new Vector2(8, 12), 1f, SpriteEffects.None, 0f);
        batch.Draw(jumping ? _heroJump : _hero, hero, null, Color.White, 0f, new Vector2(8, 16), 1f, SpriteEffects.None, 0f);
        batch.End();
    }
}

/// <summary>The Text chapter: a shadow, an outline, a glow, centred text and rich text.</summary>
public class TextPicture : FontStashGame
{
    private readonly Saver _saver;
    private int _frame;

    public TextPicture(string output) => _saver = new Saver(output);

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        if (++_frame == 3)
            _saver.Take(Paint());
        _saver.Update(this);
    }

    private RenderTarget2D Paint()
    {
        FontStashGame game = this;
        var batch = (SpriteBatch)game.Get("_spriteBatch");
        var fonts = (FontSystem)game.Get("_fonts");
        var title = Content.Load<SpriteFont>("Fonts/Title");
        var small = Content.Load<SpriteFont>("Fonts/Hud");
        game.Call("CreateHint", Content.Load<Texture2D>("Textures/crate"));
        var sky = new Color(100, 149, 237);

        RenderTarget2D picture = Pictures.Canvas(GraphicsDevice, 1100, 330);
        GraphicsDevice.SetRenderTarget(picture);
        GraphicsDevice.Clear(Pictures.Paper);
        batch.Begin();

        batch.FillRectangle(new RectangleF(20, 20, 370, 256), sky);
        batch.DrawShadowed(title, "Shadow", new Vector2(42, 34), Color.White, Pictures.Ink * 0.6f, 4);
        game.Call("Outline", new Vector2(43, 126));
        game.Call("Glow", new Vector2(46, 206));
        string[] names = { "DrawShadowed", "Stroked", "Blurry" };
        for (int i = 0; i < names.Length; i++)
            batch.DrawString(fonts.GetFont(20), names[i], new Vector2(252, 58 + i * 78), Color.White);
        Caption("Effects", 205);

        // The word, the size that MeasureString returns, and the point it's centred on.
        var center = new Vector2(530, 148);
        Vector2 size = fonts.GetFont(48).MeasureString("PAUSED");
        batch.FillRectangle(new RectangleF(410, 20, 240, 256), new Color(40, 46, 80));
        batch.DrawRectangle(new RectangleF(center - size / 2f, size), sky, 2f);
        game.Call("Centered", center);
        batch.FillRectangle(new RectangleF(center.X - 4, center.Y - 4, 8, 8), Color.Tomato);
        Caption("origin: size / 2", 530);

        batch.FillRectangle(new RectangleF(670, 20, 410, 256), new Color(40, 46, 80));
        var hint = (RichTextLayout)game.Get("_hint");
        var corner = new Vector2(875 - hint.Size.X / 2, 148 - hint.Size.Y / 2);
        var box = new RectangleF(corner, new SizeF(hint.Size.X, hint.Size.Y));
        box.Inflate(12, 12);
        batch.DrawRectangle(box, Color.White, 2f);
        game.Call("DrawHint", corner);
        Caption("RichTextLayout { Width = 360 }", 875);

        batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return picture;

        void Caption(string text, float middle) => batch.DrawString(small, text,
            new Vector2(MathF.Round(middle - small.MeasureString(text).X / 2f), 290), Pictures.Ink);
    }
}

/// <summary>The Particles chapter: the four presets side by side.</summary>
public class ParticlePicture : Game
{
    private readonly Saver _saver;
    private SpriteBatch _batch;
    private int _frame;

    public ParticlePicture(string output)
    {
        _saver = new Saver(output);
        _ = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent() => _batch = new SpriteBatch(GraphicsDevice);

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        if (++_frame == 3)
            _saver.Take(Paint());
        _saver.Update(this);
    }

    private RenderTarget2D Paint()
    {
        const int Width = 250, Height = 230, Gap = 10;
        var glow = new Texture2DRegion(Content.Load<Texture2D>("Neon/glow"));
        var font = Content.Load<SpriteFont>("Fonts/Hud");

        // Fire and smoke run for a while, the other two are caught in the middle.
        var presets = new (string Name, ParticleEffect Effect, Vector2 At, float Seconds)[]
        {
            ("Fire", Effects.Fire(glow), new(125, 196), 3f),
            ("Smoke", Effects.Smoke(glow), new(125, 206), 4f),
            ("Explosion", Effects.Explosion(glow), new(125, 122), 0.18f),
            ("Sparks", Effects.Sparks(glow), new(125, 184), 0.3f),
        };

        var panels = new RenderTarget2D[presets.Length];
        for (int i = 0; i < presets.Length; i++)
        {
            var (name, effect, at, seconds) = presets[i];
            effect.Position = at;
            if (!effect.AutoTrigger)
                effect.Trigger(at);
            for (float time = 0f; time < seconds; time += 1f / 60f)
                effect.Update(1f / 60f);

            panels[i] = Pictures.Canvas(GraphicsDevice, Width, Height);
            GraphicsDevice.SetRenderTarget(panels[i]);
            GraphicsDevice.Clear(Pictures.Night);
            BlendState blend = name == "Smoke" ? BlendState.AlphaBlend : BlendState.Additive;
            GraphicsDevice.BlendState = blend;
            _batch.Begin(blendState: blend);
            _batch.Draw(effect);
            _batch.End();
            _batch.Begin();
            _batch.DrawString(font, name, new Vector2(12, 8), Color.White);
            _batch.DrawString(font, $"{effect.ActiveParticles} particles", new Vector2(12, Height - 28), new Color(170, 180, 210));
            _batch.End();
        }

        RenderTarget2D picture = Pictures.Canvas(GraphicsDevice, 1050, 250);
        GraphicsDevice.SetRenderTarget(picture);
        GraphicsDevice.Clear(Pictures.Paper);
        _batch.Begin();
        for (int i = 0; i < panels.Length; i++)
            _batch.Draw(panels[i], new Vector2(Gap + i * (Width + Gap), Gap), Color.White);
        _batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return picture;
    }
}

/// <summary>The UI chapter: its menu with pixel-art buttons, and its HUD over a level.</summary>
public class UiPicture : UI.Game1
{
    private readonly Saver _saver;
    private SpriteBatch _batch;
    private Level _level;
    private OrthographicCamera _camera;
    private ViewportAdapter _viewport;
    private const int Width = 640, Height = 360;     // so that both fit side by side
    private RenderTarget2D _menuPicture;
    private UI.Hud _hud;
    private int _frame;

    public UiPicture(string output)
    {
        _saver = new Saver(output);
        Pictures.Resize(this, Width, Height);
    }

    protected override void Initialize()
    {
        base.Initialize();
        _batch = new SpriteBatch(GraphicsDevice);
        _level = new Level(this);
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 320, 180);
        _camera = new OrthographicCamera(_viewport);
    }

    protected override void Update(GameTime gameTime)
    {
        UI.Game1 game = this;
        _frame++;
        if (_frame == 3)
        {
            game.Set("_playerName", "Ada");
            game.Call("ShowTitle");
            game.Call("AddNameBox");
            var menu = (StackPanel)game.Get("_menu");
            List<Button> buttons = menu.Children.OfType<Button>().ToList();
            foreach (Button button in buttons)
                game.Call("UsePanelTexture", button);
            buttons.Single(button => button.Text == "Options").IsFocused = true;
        }
        if (_frame == 12)
        {
            ((StackPanel)game.Get("_menu")).RemoveFromRoot();
            _hud = new UI.Hud(Content.Load<Texture2D>("Sprites/heart"));
            _hud.Update(lives: 2, score: 2450, health: 0.85f, dt: 1f);
        }
        if (_frame == 16)
            _hud.Update(lives: 2, score: 2450, health: 0.6f, dt: 0f);      // just hit
        base.Update(Pictures.Step(_frame));
    }

    protected override void Draw(GameTime gameTime)
    {
        if (_frame == 8)
        {
            _menuPicture = Pictures.Canvas(GraphicsDevice, Width, Height);
            GraphicsDevice.SetRenderTarget(_menuPicture);
            base.Draw(gameTime);
            GraphicsDevice.SetRenderTarget(null);
        }
        if (_frame == 20)
            _saver.Take(Paint());
        GraphicsDevice.Clear(Color.Black);
        _saver.Update(this);
    }

    private RenderTarget2D Paint()
    {
        RenderTarget2D gamePicture = Pictures.Canvas(GraphicsDevice, Width, Height);
        GraphicsDevice.SetRenderTarget(gamePicture);
        _viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _camera.LookAt(new Vector2(310, 182));
        _level.Draw(_batch, _camera, new Vector2(214, 208), jumping: false);
        GumService.Default.Draw();

        RenderTarget2D picture = Pictures.Canvas(GraphicsDevice, 1310, 380);
        GraphicsDevice.SetRenderTarget(picture);
        GraphicsDevice.Clear(Pictures.Paper);
        _batch.Begin();
        _batch.Draw(_menuPicture, new Vector2(10, 10), Color.White);
        _batch.Draw(gamePicture, new Vector2(20 + Width, 10), Color.White);
        _batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return picture;
    }
}

/// <summary>The Tilemaps chapter: which tiles the collision code looks at.</summary>
public class TilePicture : Game
{
    private readonly Saver _saver;
    private SpriteBatch _batch;
    private int _frame;

    public TilePicture(string output)
    {
        _saver = new Saver(output);
        _ = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = 960, PreferredBackBufferHeight = 528 };
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent() => _batch = new SpriteBatch(GraphicsDevice);

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        if (++_frame == 3)
            _saver.Take(Paint());
        _saver.Update(this);
    }

    private RenderTarget2D Paint()
    {
        var level = new Level(this);
        var solidTiles = new SolidTiles(level.Map, "Ground");
        var viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 264);
        var camera = new OrthographicCamera(viewport);

        // The hero runs to the right, and is about to land next to the crates.
        const float Dt = 1f / 60f;
        var player = new Tilemaps.Player { Position = new Vector2(546, 196), Velocity = new Vector2(120, 260) };
        Rectangle now = player.Hitbox, next = now;
        next.Offset((int)(player.Velocity.X * Dt), (int)(player.Velocity.Y * Dt));
        Rectangle area = Rectangle.Union(now, next);
        area.Inflate(level.Map.TileWidth, level.Map.TileHeight);
        var solids = new List<Rectangle>();
        solidTiles.GetSolidsAround(area, solids);
        Console.WriteLine($"{solids.Count} solid tiles around the hero");

        RenderTarget2D picture = Pictures.Canvas(GraphicsDevice, 960, 528);
        GraphicsDevice.SetRenderTarget(picture);
        viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        camera.LookAt(new Vector2(470, 272 - 132));
        level.Draw(_batch, camera, player.Position, jumping: true);

        _batch.Begin(transformMatrix: camera.GetViewMatrix());
        foreach (Rectangle solid in solids)
            _batch.DrawRectangle(solid, Color.Tomato, 1.5f);
        _batch.DrawRectangle(area, Color.White, 1f);
        _batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return picture;
    }
}

/// <summary>The Physics chapter: a pile of crates, before and after a ball hits it.</summary>
public class PhysicsPicture : Physics.PhysicsGame
{
    private readonly Saver _saver;
    private RenderTarget2D _before, _after;
    private int _frame;

    public PhysicsPicture(string output)
    {
        _saver = new Saver(output);
        SoundEffect.MasterVolume = 0f;
    }

    protected override void Initialize()
    {
        base.Initialize();
        // The chapter adds breaking crates later: here, all of them stay.
        foreach (Body crate in (List<Body>)((Physics.PhysicsGame)this).Get("_crates"))
            crate.FixtureList[0].AfterCollision = null;
    }

    protected override void Update(GameTime gameTime)
    {
        _frame++;
        if (_frame == 60)
            ((Physics.PhysicsGame)this).Call("Throw", new Vector2(2, 13), new Vector2(20, 8.5f));
        base.Update(Pictures.Step(_frame));
    }

    protected override void Draw(GameTime gameTime)
    {
        if (_frame == 97) _before ??= Shoot();
        if (_frame == 330) _after ??= Shoot();
        if (_frame == 331) _saver.Take(Paint());
        GraphicsDevice.Clear(Color.Black);
        _saver.Update(this);
    }

    private RenderTarget2D Shoot()
    {
        RenderTarget2D shot = Pictures.Canvas(GraphicsDevice, 960, 540);
        GraphicsDevice.SetRenderTarget(shot);
        base.Draw(Pictures.Step(_frame));

        // The ground is only a line in the physics world, so show where it is.
        using var batch = new SpriteBatch(GraphicsDevice);
        var tiles = Content.Load<Texture2D>("Sprites/tiles");
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(2f));
        for (int x = 0; x < 480; x += 16)
        {
            batch.Draw(tiles, new Vector2(x, 240), new Rectangle(0, 0, 16, 16), Color.White);
            batch.Draw(tiles, new Vector2(x, 256), new Rectangle(16, 0, 16, 16), Color.White);
        }
        batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return shot;
    }

    private RenderTarget2D Paint()
    {
        using var batch = new SpriteBatch(GraphicsDevice);
        var part = new Rectangle(370, 180, 590, 360);
        RenderTarget2D picture = Pictures.Canvas(GraphicsDevice, 1200, 380);
        GraphicsDevice.SetRenderTarget(picture);
        GraphicsDevice.Clear(Pictures.Paper);
        batch.Begin();
        batch.Draw(_before, new Vector2(5, 10), part, Color.White);
        batch.Draw(_after, new Vector2(605, 10), part, Color.White);
        batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return picture;
    }
}

/// <summary>The Debugging chapter: the debug view and the tuning panel over a level.</summary>
public class TuningPicture : Debugging.TuningGame
{
    private readonly Saver _saver;
    private int _frame;

    public TuningPicture(string output)
    {
        _saver = new Saver(output);
        Pictures.Resize(this, 600, 270);        // drawn twice as big at the end
    }

    protected override void Draw(GameTime gameTime)
    {
        _frame++;
        // ImGui works out the size of a panel in its first frames.
        if (_frame == 1) ((Debugging.TuningGame)this).Set("_showTuning", true);
        if (_frame < 6) base.Draw(Pictures.Step(_frame));
        if (_frame == 6) _saver.Take(Paint());
        GraphicsDevice.Clear(Color.Black);
        _saver.Update(this);
    }

    private RenderTarget2D Paint()
    {
        using var batch = new SpriteBatch(GraphicsDevice);
        var level = new Level(this);
        var viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 300, 135);
        var camera = new OrthographicCamera(viewport);

        var hero = new Vector2(286, 166);
        var slime = new Vector2(330, 208);
        var debug = new Debugging.DebugView { Enabled = true };
        debug.Box(new RectangleF(hero.X - 5, hero.Y - 14, 10, 14), Color.Lime);
        debug.Box(new RectangleF(slime.X - 7, slime.Y - 10, 14, 10), Color.Lime);
        debug.Line(hero - new Vector2(0, 8), hero - new Vector2(0, 8) + new Vector2(30, -26), Color.Yellow);

        RenderTarget2D small = Pictures.Canvas(GraphicsDevice, 600, 270);
        GraphicsDevice.SetRenderTarget(small);
        viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        camera.LookAt(new Vector2(228, 172));       // the panel is on the left
        level.Draw(batch, camera, hero, jumping: true, slime);
        debug.Draw(batch, camera.GetViewMatrix());
        ((Debugging.TuningGame)this).Call("DrawTuning", Pictures.Step(_frame));

        RenderTarget2D picture = Pictures.Canvas(GraphicsDevice, 1200, 540);
        GraphicsDevice.SetRenderTarget(picture);
        batch.Begin(samplerState: SamplerState.PointClamp);
        batch.Draw(small, picture.Bounds, Color.White);
        batch.End();
        GraphicsDevice.SetRenderTarget(null);
        return picture;
    }
}
