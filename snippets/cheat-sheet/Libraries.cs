// The common libraries for the cheat sheet, all in one game. It runs with the starter assets.
using System.IO;
using Apos.Input;
using AsepriteDotNet.Aseprite;
using FontStashSharp;
using Gum;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Aseprite;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;
using MonoGame.Extended.Tilemaps.Rendering;
using MonoGame.Extended.Tweening;
using MonoGame.Extended.ViewportAdapters;
// [snippet:Aliases]
// When two libraries have a class with the same name, choose one:
using AnimatedSprite = MonoGame.Aseprite.AnimatedSprite;
using BlendState = Microsoft.Xna.Framework.Graphics.BlendState;
using Button = Gum.Forms.Controls.Button;
using SpriteSheet = MonoGame.Aseprite.SpriteSheet;
using Tilemap = MonoGame.Extended.Tilemaps.Tilemap;
// [/snippet:Aliases]

namespace CheatSheet;

public class LibrarySheet : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Vector2 _position;
    private int _level;

    public bool Started { get; private set; }
    public Vector2 PlayerPosition => _position;

    public LibrarySheet()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280, PreferredBackBufferHeight = 720,
        };
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
    }

    // [snippet:CameraFields]
    private ViewportAdapter _viewport;
    private OrthographicCamera _camera;
    // [/snippet:CameraFields]

    // [snippet:MapFields]
    private Tilemap _map;
    private readonly TilemapSpriteBatchRenderer _mapRenderer = new()
        { BlendState = BlendState.AlphaBlend };
    // [/snippet:MapFields]

    // [snippet:AnimationFields]
    private AnimatedSprite _run;
    // [/snippet:AnimationFields]

    // [snippet:TweenFields]
    // Tweens change public fields or properties of an object, here Title.Position.
    private readonly Tweener _tweener = new();
    private readonly Title _title = new();
    // [/snippet:TweenFields]

    // [snippet:InputFields]
    // Space on the keyboard, or A on any gamepad.
    private readonly ICondition _jumpButton = new AnyCondition(
        new KeyboardCondition(Keys.Space),
        new AnyGamePadCondition(GamePadButton.A));
    // [/snippet:InputFields]

    // [snippet:FontFields]
    private readonly FontSystem _fonts = new();
    // [/snippet:FontFields]

    public class Title
    {
        public Vector2 Position = new(640f, -60f);
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // [snippet:MapLoad]
        // In LoadContent:
        _map = Content.Load<Tilemap>("Maps/level1");
        _mapRenderer.LoadTilemap(_map);

        var objects = _map.Layers.GetLayer<TilemapObjectLayer>("Objects");
        foreach (TilemapObject thing in objects.Objects)
        {
            if (thing.Class == "PlayerStart")
                _position = thing.Position;
        }
        // [/snippet:MapLoad]

        // [snippet:AnimationLoad]
        // In LoadContent:
        var file = Content.Load<AsepriteFile>("Aseprite/hero");
        SpriteSheet sheet = file.CreateSpriteSheet(GraphicsDevice,
            onlyVisibleLayers: true);
        _run = sheet.CreateAnimatedSprite("Run");       // the name of a tag
        _run.Origin = new Vector2(8f, 16f);             // the middle of the feet
        _run.Play();
        // [/snippet:AnimationLoad]

        // [snippet:FontLoad]
        // In LoadContent:
        using Stream stream = TitleContainer.OpenStream(
            "Content/Fonts/SpaceGrotesk-Bold.ttf");
        _fonts.AddFont(stream);
        // [/snippet:FontLoad]

        // [snippet:InputSetup]
        // In LoadContent:
        InputHelper.Setup(this);
        // [/snippet:InputSetup]
    }

    protected override void Initialize()
    {
        base.Initialize();

        // [snippet:CameraSetup]
        // In Initialize, after base.Initialize(): the game shows 480 x 270 units.
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 270);
        _camera = new OrthographicCamera(_viewport);
        _camera.EnableWorldBounds(new Rectangle(0, 0, 1600, 900));
        // [/snippet:CameraSetup]
        _camera.EnableWorldBounds(_map.WorldBounds);

        // [snippet:TweenStart]
        // To start one:
        _tweener.TweenTo(_title, title => title.Position, new Vector2(640f, 120f),
                duration: 0.8f, delay: 0.5f)
            .Easing(EasingFunctions.BackOut);
        // [/snippet:TweenStart]

        // [snippet:Menu]
        // In Initialize, after base.Initialize():
        GumService.Default.Initialize(this);
        GumService.Default.EnableZoomToWindow();

        var menu = new StackPanel { Spacing = 10 };
        menu.AddToRoot();
        menu.Anchor(Anchor.Center);

        var play = new Button { Text = "Play", Width = 280 };
        play.Click += (_, _) => { menu.RemoveFromRoot(); StartGame(); };
        menu.AddChild(play);
        play.IsFocused = true;
        // [/snippet:Menu]
        GumService.Default.UseKeyboardDefaults();
    }

    private void StartGame()
    {
        Started = true;
        _level = 1;
    }

    protected override void Update(GameTime gameTime)
    {
        // [snippet:InputUpdate]
        // In Update: the setup comes first, the cleanup last.
        InputHelper.UpdateSetup(gameTime);

        if (_jumpButton.Pressed())              // or Held, HeldOnly, Released
            Jump();
        if (KeyboardCondition.Held(Keys.Right))
            _position.X += 100f * gameTime.GetElapsedSeconds();

        InputHelper.UpdateCleanup();
        // [/snippet:InputUpdate]

        // [snippet:CameraUpdate]
        // In Update:
        _viewport.Reset();
        _camera.LookAt(_position);
        Vector2 mouseInWorld = _camera.ScreenToWorld(
            Mouse.GetState().Position.ToVector2());
        // [/snippet:CameraUpdate]

        // [snippet:MapUpdate]
        // In Update, for animated tiles:
        _mapRenderer.Update(gameTime);
        // [/snippet:MapUpdate]

        // [snippet:AnimationUpdate]
        // In Update:
        _run.Update(gameTime);
        // [/snippet:AnimationUpdate]

        // [snippet:TweenUpdate]
        // In Update:
        _tweener.Update(gameTime.GetElapsedSeconds());
        // [/snippet:TweenUpdate]

        // [snippet:MenuUpdate]
        // In Update:
        GumService.Default.Update(gameTime);
        // [/snippet:MenuUpdate]
        base.Update(gameTime);
    }

    private void Jump() => _position.Y -= 1f;

    protected override void Draw(GameTime gameTime)
    {
        // [snippet:CameraDraw]
        // In Draw:
        _viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // [/snippet:CameraDraw]

        // [snippet:MapDraw]
        // In Draw. The renderer calls Begin and End itself.
        _mapRenderer.Draw(_spriteBatch, _camera);
        // [/snippet:MapDraw]

        // [snippet:CameraDraw]
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _camera.GetViewMatrix());
        // ...everything that moves with the camera
        // [/snippet:CameraDraw]
        // [snippet:AnimationDraw]
        // In Draw, between Begin and End:
        _run.Draw(_spriteBatch, _position);
        // [/snippet:AnimationDraw]
        // [snippet:CameraDraw]
        _spriteBatch.End();
        // [/snippet:CameraDraw]

        // [snippet:FontDraw]
        // In Draw:
        _spriteBatch.Begin();
        SpriteFontBase font = _fonts.GetFont(64);       // any size, at any time
        _spriteBatch.DrawString(font, "My Game", _title.Position, Color.White,
            origin: font.MeasureString("My Game") / 2f,
            effect: FontSystemEffect.Stroked, effectAmount: 3);
        _spriteBatch.End();
        // [/snippet:FontDraw]

        // [snippet:MenuDraw]
        // At the end of Draw, outside Begin and End:
        GumService.Default.Draw();
        // [/snippet:MenuDraw]
        base.Draw(gameTime);
    }
}
