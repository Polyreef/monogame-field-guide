using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CameraExamples;

public class CameraGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _hero, _tiles, _hills, _pixel;
    private SpriteFont _font;
    private Camera2D _camera;
    private Vector2 _player, _playerVelocity;
    private readonly Rectangle _world = new Rectangle(0, 0, 3200, 1800);
    private int _previousScroll;

    public CameraGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        _tiles = Content.Load<Texture2D>("Sprites/tiles");
        _hills = Content.Load<Texture2D>("Sprites/hills");
        _font = Content.Load<SpriteFont>("Fonts/Hud");
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    // [snippet:Setup]
    protected override void Initialize()
    {
        base.Initialize();
        Viewport viewport = GraphicsDevice.Viewport;
        _camera = new Camera2D(viewport.Width, viewport.Height) { Zoom = 2f };
    }
    // [/snippet:Setup]

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState keyboard = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();

        // Move the player around the world.
        Vector2 input = Vector2.Zero;
        if (keyboard.IsKeyDown(Keys.Left)) input.X -= 1;
        if (keyboard.IsKeyDown(Keys.Right)) input.X += 1;
        if (keyboard.IsKeyDown(Keys.Up)) input.Y -= 1;
        if (keyboard.IsKeyDown(Keys.Down)) input.Y += 1;
        if (input != Vector2.Zero)
            input.Normalize();
        _playerVelocity = input * 300f;
        _player += _playerVelocity * dt;

        // Look a little ahead of the player, glide there, and stay inside the world.
        Vector2 target = _player + _playerVelocity * 0.25f;
        _camera.Follow(target, dt, sharpness: 6f);
        _camera.ClampTo(_world);

        // Mouse wheel: zoom by 10% per notch, towards the mouse pointer.
        int notches = (mouse.ScrollWheelValue - _previousScroll) / 120;
        _previousScroll = mouse.ScrollWheelValue;
        if (notches != 0)
        {
            float zoom = MathHelper.Clamp(_camera.Zoom * MathF.Pow(1.1f, notches), 0.5f,
                4f);
            _camera.ZoomAt(mouse.Position.ToVector2(), zoom);
        }

        // Clicking places a coin at the world position under the mouse.
        if (mouse.LeftButton == ButtonState.Pressed)
        {
            Vector2 clicked = _camera.ScreenToWorld(mouse.Position.ToVector2());
            // ... spawn something at 'clicked'
        }

        base.Update(gameTime);
    }
    // [/snippet:Update]

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // 1. A far-away background layer: moves at a fifth of the world's speed.
        _spriteBatch.Begin(samplerState: SamplerState.PointWrap,
            transformMatrix: _camera.GetTransform(parallax: 0.2f));
        // A source rectangle wider than the texture repeats it, thanks to PointWrap.
        _spriteBatch.Draw(_hills, new Rectangle(-4000, 120, 16000, 240),
            new Rectangle(0, 0, 4000, 60), Color.White);
        _spriteBatch.End();

        // 2. The world, through the camera.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _camera.Transform);
        DrawVisibleTiles(_camera);
        _spriteBatch.Draw(_hero, _player, null, Color.White, 0f, new Vector2(8, 16), 1f,
            SpriteEffects.None, 0f);
        _spriteBatch.End();

        // 3. The HUD, in screen coordinates: no camera.
        _spriteBatch.Begin();
        _spriteBatch.DrawString(_font, $"Zoom {_camera.Zoom:0.00}", new Vector2(10, 10),
            Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    // [snippet:Culling]
    private void DrawVisibleTiles(Camera2D camera)
    {
        const int TileSize = 16;
        Rectangle visible = camera.VisibleArea;

        // Only the tiles that overlap the visible area, plus one for safety.
        int firstColumn = Math.Max(0, visible.Left / TileSize - 1);
        int lastColumn = Math.Min(_world.Width / TileSize - 1,
            visible.Right / TileSize + 1);
        int firstRow = Math.Max(0, visible.Top / TileSize - 1);
        int lastRow = Math.Min(_world.Height / TileSize - 1, visible.Bottom / TileSize + 1);

        for (int row = firstRow; row <= lastRow; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                if ((row + column) % 7 != 0)
                    // a sparse pattern of crates
                    continue;
                var source = new Rectangle(16, 16, TileSize, TileSize);
                _spriteBatch.Draw(_tiles, new Vector2(column * TileSize,
                    row * TileSize), source, Color.White);
            }
        }
    }
    // [/snippet:Culling]

    // [snippet:SplitScreen]
    private void DrawSplitScreen(Camera2D left, Camera2D right)
    {
        Viewport full = GraphicsDevice.Viewport;
        var leftView = new Viewport(0, 0, full.Width / 2, full.Height);
        var rightView = new Viewport(full.Width / 2, 0, full.Width - full.Width / 2,
            full.Height);

        // Each camera's ViewSize should match its half of the window:
        // new Camera2D(full.Width / 2, full.Height).
        // SpriteBatch draws into this area only
        GraphicsDevice.Viewport = leftView;
        _spriteBatch.Begin(transformMatrix: left.Transform);
        DrawVisibleTiles(left);
        _spriteBatch.End();

        GraphicsDevice.Viewport = rightView;
        _spriteBatch.Begin(transformMatrix: right.Transform);
        DrawVisibleTiles(right);
        _spriteBatch.End();

        GraphicsDevice.Viewport = full;              // restore, for the HUD
    }
    // [/snippet:SplitScreen]
}
