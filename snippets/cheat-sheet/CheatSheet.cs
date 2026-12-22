// Code for the cheat sheet. Every region compiles against MonoGame 3.8.6.1.
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using Microsoft.Xna.Framework.Media;

namespace CheatSheet;

// [snippet:Skeleton]
public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    public Game1()                               // 1. no graphics device yet
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()         // 2. the device exists now
    {
        base.Initialize();                       // this calls LoadContent
    }

    protected override void LoadContent()        // 3. load assets here
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime) // 4. each frame: logic
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)   // 5. each frame: drawing
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();
        // _spriteBatch.Draw(...) and _spriteBatch.DrawString(...) go here
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
// [/snippet:Skeleton]

public record SaveData(int Level, int Score);

// [snippet:SaveContext]
// Once, next to your save data: the source generator writes the JSON code at
// build time, so saving still works in trimmed and AOT builds.
[JsonSerializable(typeof(SaveData))]
internal partial class GameJson : JsonSerializerContext { }
// [/snippet:SaveContext]

public class Sheet : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _player, _pixel;
    private SpriteFont _font;
    private SoundEffect _jump;
    private Song _music;
    private Effect _effect;
    private Model _model;
    private RenderTarget2D _target;
    private KeyboardState _keys, _previousKeys;
    private Vector2 _position, _velocity, _cameraPosition;
    private float _rotation, _zoom = 1f;

    public Sheet()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";

        // [snippet:Window]
        // In the constructor, these apply when the window opens. Anywhere else,
        // call _graphics.ApplyChanges() after changing them.
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.IsFullScreen = false;
        _graphics.HardwareModeSwitch = false;          // borderless fullscreen
        _graphics.SynchronizeWithVerticalRetrace = true;  // vsync
        Window.Title = "My Game";
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
        IsFixedTimeStep = true;                        // the default
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0);
        // [/snippet:Window]
    }

    private void WindowAtRuntime()
    {
        // [snippet:WindowRuntime]
        _graphics.IsFullScreen = !_graphics.IsFullScreen;
        _graphics.ApplyChanges();

        int screenWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
        Rectangle window = Window.ClientBounds;      // the window's size and place
        Rectangle drawArea = GraphicsDevice.Viewport.Bounds;
        bool focused = IsActive;                     // false when in the background
        // [/snippet:WindowRuntime]
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // [snippet:Load]
        // Names are relative to Content/, with no extension, and case-sensitive.
        _player = Content.Load<Texture2D>("Sprites/player");
        _font = Content.Load<SpriteFont>("Fonts/Hud");
        _jump = Content.Load<SoundEffect>("Sounds/jump");
        _music = Content.Load<Song>("Music/theme");
        _effect = Content.Load<Effect>("Effects/Grayscale");
        _model = Content.Load<Model>("Models/ship");

        // A 1x1 white texture: tint and stretch it for rectangles and lines.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        // Data files copied by IncludeCopy are read with TitleContainer.
        using Stream stream = TitleContainer.OpenStream("Content/Data/level1.json");
        // [/snippet:Load]
    }

    private void DrawSprites()
    {
        // [snippet:Draw]
        _spriteBatch.Begin();

        // At a position, untinted.
        _spriteBatch.Draw(_player, new Vector2(100, 100), Color.White);

        // Stretched to fill a rectangle; half transparent.
        var area = new Rectangle(200, 100, 64, 64);
        _spriteBatch.Draw(_player, area, Color.White * 0.5f);

        // Everything: one frame of a sprite sheet, rotated around its centre,
        // scaled, flipped, at a layer depth (only used by some sort modes).
        var frame = new Rectangle(32, 0, 32, 32);
        var origin = new Vector2(16, 16);
        _spriteBatch.Draw(_player, _position, frame, Color.White, _rotation, origin,
            2f, SpriteEffects.FlipHorizontally, 0f);

        // A filled rectangle and a line from the 1x1 white pixel.
        _spriteBatch.Draw(_pixel, new Rectangle(10, 10, 200, 20), Color.DarkRed);
        Vector2 from = new(50, 300), to = new(250, 350);
        Vector2 line = to - from;
        _spriteBatch.Draw(_pixel, from, null, Color.Yellow,
            MathF.Atan2(line.Y, line.X), new Vector2(0f, 0.5f),
            new Vector2(line.Length(), 2f), SpriteEffects.None, 0f);

        _spriteBatch.End();
        // [/snippet:Draw]
    }

    private void BeginOptions(Matrix cameraMatrix)
    {
        // [snippet:Begin]
        _spriteBatch.Begin(
            sortMode: SpriteSortMode.Deferred,       // draw in call order (default)
            blendState: BlendState.AlphaBlend,       // normal transparency (default)
            samplerState: SamplerState.PointClamp,   // sharp pixel art
            transformMatrix: cameraMatrix);          // a camera
        // [/snippet:Begin]
        _spriteBatch.End();
    }

    private void DrawText(int score)
    {
        // [snippet:Text]
        _spriteBatch.DrawString(_font, $"Score: {score}", new Vector2(20, 20),
            Color.White);

        // Centred: measure, then use half the size as the origin.
        string title = "Game Over";
        Vector2 size = _font.MeasureString(title);
        Vector2 center = GraphicsDevice.Viewport.Bounds.Center.ToVector2();
        _spriteBatch.DrawString(_font, title, center, Color.White, 0f, size / 2f,
            1f, SpriteEffects.None, 0f);
        // [/snippet:Text]
    }

    private void KeyboardAndMouse(float dt)
    {
        // [snippet:Keyboard]
        // Once per Update: keep last frame's state to detect presses.
        _previousKeys = _keys;
        _keys = Keyboard.GetState();

        bool held = _keys.IsKeyDown(Keys.Right);
        bool pressed = _keys.IsKeyDown(Keys.Space)
            && _previousKeys.IsKeyUp(Keys.Space);
        bool released = _keys.IsKeyUp(Keys.Space)
            && _previousKeys.IsKeyDown(Keys.Space);

        // Movement that's the same speed diagonally.
        Vector2 move = Vector2.Zero;
        if (_keys.IsKeyDown(Keys.A)) move.X -= 1;
        if (_keys.IsKeyDown(Keys.D)) move.X += 1;
        if (_keys.IsKeyDown(Keys.W)) move.Y -= 1;     // y grows downwards
        if (_keys.IsKeyDown(Keys.S)) move.Y += 1;
        if (move != Vector2.Zero)
            move.Normalize();
        _position += move * 200f * dt;
        // [/snippet:Keyboard]

        // [snippet:Mouse]
        MouseState mouse = Mouse.GetState();
        Point position = mouse.Position;                 // window pixels
        bool clicking = mouse.LeftButton == ButtonState.Pressed;
        int wheel = mouse.ScrollWheelValue;              // compare with last frame's
        // [/snippet:Mouse]
    }

    private void Pads(float dt)
    {
        // [snippet:GamePad]
        GamePadState pad = GamePad.GetState(PlayerIndex.One);
        if (pad.IsConnected)
        {
            Vector2 stick = pad.ThumbSticks.Left;    // -1 to 1, and y points UP
            stick.Y = -stick.Y;
            _position += stick * 200f * dt;

            bool jump = pad.IsButtonDown(Buttons.A);
            float trigger = pad.Triggers.Right;      // 0 to 1
            GamePad.SetVibration(PlayerIndex.One, 0.5f, 0.5f);   // stop with 0, 0
        }
        // [/snippet:GamePad]

        // [snippet:Touch]
        foreach (TouchLocation touch in TouchPanel.GetState())
        {
            if (touch.State == TouchLocationState.Pressed)
                _position = touch.Position;          // in pixels
        }
        // [/snippet:Touch]
    }

    private void Sound()
    {
        // [snippet:Audio]
        _jump.Play();                                // fire and forget
        _jump.Play(volume: 0.5f, pitch: 0.2f, pan: -1f);  // pitch and pan: -1 to 1

        SoundEffectInstance engine = _jump.CreateInstance();  // one you can control
        engine.IsLooped = true;
        engine.Play();
        engine.Stop();

        MediaPlayer.IsRepeating = true;              // music streams from disk
        MediaPlayer.Volume = 0.6f;
        MediaPlayer.Play(_music);
        SoundEffect.MasterVolume = 0.8f;             // every sound effect
        // [/snippet:Audio]
    }

    protected override void Update(GameTime gameTime)
    {
        // [snippet:Time]
        // Seconds since the last Update: multiply every speed by it.
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float total = (float)gameTime.TotalGameTime.TotalSeconds;
        _position += _velocity * dt;
        // [/snippet:Time]
        base.Update(gameTime);
    }

    private void Maths(Vector2 enemy, float speed)
    {
        // [snippet:Vectors]
        Vector2 toEnemy = enemy - _position;
        float distance = toEnemy.Length();              // or Vector2.Distance(a, b)
        Vector2 direction = toEnemy / distance;         // length 1, if distance > 0
        bool near = toEnemy.LengthSquared() < 100f * 100f;   // no square root

        // An angle in radians, clockwise from +x, and the direction it points to.
        float angle = MathF.Atan2(toEnemy.Y, toEnemy.X);
        Vector2 heading = new(MathF.Cos(angle), MathF.Sin(angle));
        Vector2 turned = Vector2.Rotate(heading, MathHelper.PiOver2);   // by 90°

        Vector2 between = Vector2.Lerp(_position, enemy, 0.25f);   // 25% of the way
        float facing = Vector2.Dot(heading, direction); // 1 ahead, 0 aside, -1 behind
        Vector2 bounced = Vector2.Reflect(_velocity, -Vector2.UnitY);  // off a floor
        // [/snippet:Vectors]

        // [snippet:MathHelper]
        float hp = MathHelper.Clamp(150f, 0f, 100f);           // 100
        float half = MathHelper.Lerp(0f, 10f, 0.5f);           // 5
        float radians = MathHelper.ToRadians(90f);             // MathHelper.PiOver2
        float wrapped = MathHelper.WrapAngle(4f);              // into -Pi to Pi
        float chance = Random.Shared.NextSingle();             // 0 to 1
        int roll = Random.Shared.Next(1, 7);                   // 1 to 6
        // [/snippet:MathHelper]

        // [snippet:Colors]
        Color orange = new(255, 128, 0);                        // or 0 to 1 floats
        Color faded = Color.White * 0.5f;                       // half transparent
        Color mixed = Color.Lerp(Color.Red, Color.Blue, 0.5f);
        Color glowing = new(orange.R, orange.G, orange.B, (byte)0);  // adds light
        // [/snippet:Colors]
    }

    private void Collisions(Rectangle player, Rectangle wall, Vector2 a, float ra,
        Vector2 b, float rb, Point mouse)
    {
        // [snippet:Collision]
        bool touching = player.Intersects(wall);
        Rectangle overlap = Rectangle.Intersect(player, wall);  // the shared part
        bool clicked = player.Contains(mouse);

        // Circles touch when the centres are closer than the radii added up.
        bool circles = Vector2.DistanceSquared(a, b) < (ra + rb) * (ra + rb);
        // [/snippet:Collision]
    }

    private Matrix CameraMatrix()
    {
        // [snippet:Camera]
        // Puts _cameraPosition in the middle of the screen, zoomed and rotated.
        Vector2 screenCenter = GraphicsDevice.Viewport.Bounds.Center.ToVector2();
        Matrix camera =
            Matrix.CreateTranslation(-_cameraPosition.X, -_cameraPosition.Y, 0f) *
            Matrix.CreateRotationZ(-_rotation) *
            Matrix.CreateScale(_zoom, _zoom, 1f) *
            Matrix.CreateTranslation(screenCenter.X, screenCenter.Y, 0f);

        _spriteBatch.Begin(transformMatrix: camera);    // world objects
        // ...
        _spriteBatch.End();
        _spriteBatch.Begin();                           // the HUD, unmoved
        // ...
        _spriteBatch.End();

        // Screen to world, for the mouse:
        Vector2 mouseWorld = Vector2.Transform(Mouse.GetState().Position.ToVector2(),
            Matrix.Invert(camera));
        // [/snippet:Camera]
        return camera;
    }

    private void RenderTargets()
    {
        // [snippet:RenderTarget]
        // Create once, in LoadContent: a small canvas for pixel art.
        _target = new RenderTarget2D(GraphicsDevice, 320, 180);

        // In Draw: draw the game into it...
        GraphicsDevice.SetRenderTarget(_target);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        // ...the whole game, at 320x180
        _spriteBatch.End();

        // ...then draw it to the window, scaled up.
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_target, GraphicsDevice.Viewport.Bounds, Color.White);
        _spriteBatch.End();
        // [/snippet:RenderTarget]
    }

    private void Effects(float time)
    {
        // [snippet:Effect]
        // Set parameters before Begin; the names come from the .fx file.
        _effect.Parameters["Time"]?.SetValue(time);
        _spriteBatch.Begin(effect: _effect);
        _spriteBatch.Draw(_player, Vector2.Zero, Color.White);
        _spriteBatch.End();
        // [/snippet:Effect]
    }

    private void ThreeD(VertexPositionColor[] triangle, Vector3 cameraPosition)
    {
        // [snippet:ThreeD]
        var effect = new BasicEffect(GraphicsDevice)       // create once
        {
            World = Matrix.Identity,
            View = Matrix.CreateLookAt(cameraPosition, Vector3.Zero, Vector3.Up),
            Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver4,
                GraphicsDevice.Viewport.AspectRatio, 0.1f, 1000f),
            VertexColorEnabled = true,
        };

        // SpriteBatch changes these, so restore them before drawing in 3D.
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        GraphicsDevice.BlendState = BlendState.Opaque;
        GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;

        foreach (EffectPass pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList,
                triangle, 0, 1);
        }

        // A model from the content pipeline, with its own effects.
        _model.Draw(Matrix.CreateRotationY(_rotation), effect.View, effect.Projection);
        // [/snippet:ThreeD]
    }

    private void Saving(SaveData data)
    {
        // [snippet:Save]
        string folder = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "MyGame");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "save.json");

        // Write a new file, then swap it in: a crash can't leave half a save.
        string json = JsonSerializer.Serialize(data, GameJson.Default.SaveData);
        File.WriteAllText(path + ".tmp", json);
        File.Move(path + ".tmp", path, overwrite: true);

        if (File.Exists(path))
            data = JsonSerializer.Deserialize(File.ReadAllText(path),
                GameJson.Default.SaveData);
        // [/snippet:Save]
    }
}
