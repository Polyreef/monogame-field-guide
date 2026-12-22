// Renders the illustrations used in the guide. Not part of the guide's code.
//   dotnet run --project Platforms/DesktopVK -- <scene> <output.png>
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Screens;

public partial class Game1 : Game
{
    private readonly List<Action> _later = new();

    private readonly GraphicsDeviceManager _graphics;
    private readonly string _scene, _output;
    private SpriteBatch _sb;
    private Texture2D _pixel, _hero, _heroJump, _heroRun, _coin, _slime, _tiles, _glow, _particle, _ball, _paddle, _brick, _heart;
    private SpriteFont _hud, _title;
    private int _frame, _waited;
    private RenderTarget2D _rt;

    private static readonly Color Ink = new Color(27, 31, 58);
    private static readonly Color Paper = new Color(244, 246, 252);
    private static readonly Color Night = new Color(15, 18, 32);

    public Game1(string scene, string output)
    {
        _scene = scene;
        _output = output;
        _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = 640, PreferredBackBufferHeight = 360 };
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _sb = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _hero = Content.Load<Texture2D>("Sprites/hero");
        _heroRun = Content.Load<Texture2D>("Sprites/hero-run");
        _heroJump = Content.Load<Texture2D>("Sprites/hero-jump");
        _coin = Content.Load<Texture2D>("Sprites/coin");
        _slime = Content.Load<Texture2D>("Sprites/slime");
        _tiles = Content.Load<Texture2D>("Sprites/tiles");
        _ball = Content.Load<Texture2D>("Sprites/ball");
        _paddle = Content.Load<Texture2D>("Sprites/paddle");
        _brick = Content.Load<Texture2D>("Sprites/brick");
        _heart = Content.Load<Texture2D>("Sprites/heart");
        _glow = Content.Load<Texture2D>("Neon/glow");
        _particle = Content.Load<Texture2D>("Neon/particle");
        _hud = Content.Load<SpriteFont>("Fonts/Hud");
        _title = Content.Load<SpriteFont>("Fonts/Title");
    }

    protected override void Draw(GameTime gameTime)
    {
        if (++_frame < 3) { GraphicsDevice.Clear(Color.Black); return; }

        var scenes = new Dictionary<string, (int W, int H, Action Draw)>
        {
            ["fonts"] = (900, 420, Fonts),
            ["sampling"] = (900, 300, Sampling),
            ["sprite-params"] = (1100, 340, SpriteParams),
            ["blend"] = (1200, 320, Blend),
            ["atlas"] = (900, 260, Atlas),
            ["run-cycle"] = (900, 260, RunCycle),
            ["text-effects"] = (1100, 330, TextEffects),
            ["lighting"] = (1040, 470, Lighting),
            ["tileset"] = (700, 260, Tileset),
            ["particles"] = (1050, 250, ParticlePresets),
            ["ui"] = (1310, 380, UiScene),
            ["feel"] = (1100, 240, FeelScene),
            ["shaders"] = (1100, 250, ShaderGallery),
            ["crt"] = (1310, 380, ShaderCrt),
            ["3d-triangle"] = (480, 300, ThreeDTriangle),
            ["3d-crates"] = (900, 460, ThreeDCrates),
            ["3d-models"] = (900, 460, ThreeDModels),
            ["tile-collision"] = (960, 528, TileCollision),
            ["touch-controls"] = (960, 540, TouchControls),
        };
        if (!scenes.TryGetValue(_scene, out var s))
            throw new ArgumentException($"Unknown scene '{_scene}'. Known: {string.Join(", ", scenes.Keys)}");

        bool defer = Environment.GetEnvironmentVariable("MG_DEFER") == "1";
        if (_rt == null)
        {
            _rt = new RenderTarget2D(GraphicsDevice, s.W, s.H);
            GraphicsDevice.SetRenderTarget(_rt);
            s.Draw();
            GraphicsDevice.SetRenderTarget(null);
            if (defer) { GraphicsDevice.Clear(Color.Black); return; }   // read it back on a later frame
        }
        else if (++_waited < 3) { GraphicsDevice.Clear(Color.Black); return; }
        using (var fs = File.Create(_output)) _rt.SaveAsPng(fs, s.W, s.H);
        Console.WriteLine($"saved {_output} ({s.W}x{s.H})");
        foreach (var check in _later) check();       // read-backs that needed a few frames
        Exit();
    }

    // ---- helpers ----------------------------------------------------------

    private void Label(string text, Vector2 at, Color color, bool center = false, SpriteFont font = null)
    {
        font ??= _hud;
        Vector2 size = font.MeasureString(text);
        Vector2 pos = center ? at - new Vector2(MathF.Round(size.X / 2), 0) : at;
        _sb.DrawString(font, text, pos, color);
    }

    private void Rect(Rectangle r, Color c) => _sb.Draw(_pixel, r, c);

    private void Frame(Rectangle r, Color c, int t = 2)
    {
        Rect(new Rectangle(r.X, r.Y, r.Width, t), c);
        Rect(new Rectangle(r.X, r.Bottom - t, r.Width, t), c);
        Rect(new Rectangle(r.X, r.Y, t, r.Height), c);
        Rect(new Rectangle(r.Right - t, r.Y, t, r.Height), c);
    }

    private void Dot(Vector2 p, Color c, int size = 6) =>
        Rect(new Rectangle((int)p.X - size / 2, (int)p.Y - size / 2, size, size), c);
}
