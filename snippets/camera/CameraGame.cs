using System;
using System.Collections.Generic;
using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

namespace CameraExamples;

public class CameraGame : Game
{
    // [snippet:Rest]
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _hero, _tiles, _hills;
    private SpriteFont _font;

    private readonly Rectangle _world = new Rectangle(0, 0, 3200, 1800);
    private Vector2 _player = new Vector2(240, 135);
    private Vector2 _playerVelocity;
    private readonly List<Vector2> _placedCrates = new();
    // [/snippet:Rest]

    public OrthographicCamera Camera => _camera;
    public ViewportAdapter ViewportAdapter => _viewport;

    // [snippet:Rest]
    public CameraGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        _tiles = Content.Load<Texture2D>("Sprites/tiles");
        _hills = Content.Load<Texture2D>("Sprites/hills");
        _font = Content.Load<SpriteFont>("Fonts/Hud");
        InputHelper.Setup(this);
    }
    // [/snippet:Rest]

    // [snippet:Setup]
    private ViewportAdapter _viewport;
    private OrthographicCamera _camera;

    protected override void Initialize()
    {
        base.Initialize();

        // The camera sees 480 x 270 units of the world, whatever the window's size.
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 270);
        _camera = new OrthographicCamera(_viewport)
        {
            MinimumZoom = 0.5f,
            MaximumZoom = 4f,
        };
        _camera.EnableWorldBounds(_world);
    }
    // [/snippet:Setup]

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        _viewport.Reset();                    // the camera uses the current viewport
        float dt = gameTime.GetElapsedSeconds();

        MovePlayer(dt);

        // Look a little ahead of the player, and glide there.
        _camera.Follow(_player + _playerVelocity * 0.25f, dt);

        Vector2 mouseWorld = _camera.ScreenToWorld(
            InputHelper.NewMouse.Position.ToVector2());

        // Mouse wheel: zoom by 10% per notch, towards the mouse pointer.
        float notches = MouseCondition.ScrollDelta / 120f;
        if (notches != 0f)
        {
            float zoom = _camera.Zoom * MathF.Pow(1.1f, notches);
            _camera.ZoomIn(zoom - _camera.Zoom, mouseWorld);
        }

        // Clicking places something at the world position under the mouse.
        if (MouseCondition.Pressed(MouseButton.LeftButton))
            PlaceCrate(mouseWorld);

        InputHelper.UpdateCleanup();
        base.Update(gameTime);
    }
    // [/snippet:Update]

    // [snippet:Rest]
    private void MovePlayer(float dt)
    {
        Vector2 input = Vector2.Zero;
        if (KeyboardCondition.Held(Keys.Left)) input.X -= 1;
        if (KeyboardCondition.Held(Keys.Right)) input.X += 1;
        if (KeyboardCondition.Held(Keys.Up)) input.Y -= 1;
        if (KeyboardCondition.Held(Keys.Down)) input.Y += 1;
        if (input != Vector2.Zero)
            input.Normalize();
        _playerVelocity = input * 300f;
        _player += _playerVelocity * dt;
    }

    private void PlaceCrate(Vector2 position) => _placedCrates.Add(position);
    // [/snippet:Rest]

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        _viewport.Reset();                    // the letterbox: bars, if needed
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // 1. A far-away background layer: moves at a fifth of the world's speed.
        _spriteBatch.Begin(samplerState: SamplerState.PointWrap,
            transformMatrix: _camera.GetViewMatrix(new Vector2(0.2f)));
        // A source rectangle wider than the texture repeats it, thanks to PointWrap.
        _spriteBatch.Draw(_hills, new Rectangle(-4000, 120, 16000, 240),
            new Rectangle(0, 0, 4000, 60), Color.White);
        _spriteBatch.End();

        // 2. The world, through the camera.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _camera.GetViewMatrix());
        DrawVisibleCrates(_camera);
        foreach (Vector2 crate in _placedCrates)
            _spriteBatch.Draw(_tiles, crate, new Rectangle(16, 16, 16, 16), Color.White);
        _spriteBatch.Draw(_hero, _player, null, Color.White, 0f, new Vector2(8, 16), 1f,
            SpriteEffects.None, 0f);
        _spriteBatch.End();

        // 3. The HUD: scaled with the window, but it doesn't move with the camera.
        _spriteBatch.Begin(transformMatrix: _viewport.GetScaleMatrix());
        _spriteBatch.DrawString(_font, $"Zoom {_camera.Zoom:0.00}", new Vector2(10, 10),
            Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    // [snippet:Culling]
    private void DrawVisibleCrates(OrthographicCamera camera)
    {
        const int TileSize = 16;
        RectangleF visible = camera.BoundingRectangle;

        // Only the cells that overlap the visible area.
        int firstColumn = Math.Max(0, (int)visible.Left / TileSize);
        int lastColumn = Math.Min(_world.Width / TileSize - 1,
            (int)visible.Right / TileSize);
        int firstRow = Math.Max(0, (int)visible.Top / TileSize);
        int lastRow = Math.Min(_world.Height / TileSize - 1,
            (int)visible.Bottom / TileSize);

        for (int row = firstRow; row <= lastRow; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                if ((row + column) % 7 != 0)
                    continue;                 // a sparse pattern of crates
                var source = new Rectangle(16, 16, TileSize, TileSize);
                _spriteBatch.Draw(_tiles, new Vector2(column * TileSize,
                    row * TileSize), source, Color.White);
            }
        }
    }
    // [/snippet:Culling]

    // [snippet:PixelSnap]
    /// <summary>The view matrix, moved to the nearest whole screen pixel.</summary>
    private Matrix GetSnappedViewMatrix()
    {
        Matrix view = _camera.GetViewMatrix();
        view.M41 = MathF.Round(view.M41);     // the sideways part of the movement
        view.M42 = MathF.Round(view.M42);     // the up-and-down part
        return view;
    }
    // [/snippet:PixelSnap]

    // [snippet:SplitScreen]
    private OrthographicCamera _leftCamera, _rightCamera;
    private Viewport _leftHalf, _rightHalf;

    private void SetUpSplitScreen()
    {
        int width = GraphicsDevice.PresentationParameters.BackBufferWidth;
        int height = GraphicsDevice.PresentationParameters.BackBufferHeight;
        _leftHalf = new Viewport(0, 0, width / 2, height);
        _rightHalf = new Viewport(width / 2, 0, width - width / 2, height);

        // A camera made from the graphics device takes its size from the viewport
        // that's active now, so set each half first.
        GraphicsDevice.Viewport = _leftHalf;
        _leftCamera = new OrthographicCamera(GraphicsDevice) { Zoom = 2f };
        GraphicsDevice.Viewport = _rightHalf;
        _rightCamera = new OrthographicCamera(GraphicsDevice) { Zoom = 2f };
    }

    private void DrawSplitScreen()
    {
        DrawHalf(_leftHalf, _leftCamera);
        DrawHalf(_rightHalf, _rightCamera);
    }

    private void DrawHalf(Viewport half, OrthographicCamera camera)
    {
        GraphicsDevice.Viewport = half;       // SpriteBatch draws into this area only
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: camera.GetViewMatrix());
        DrawVisibleCrates(camera);
        _spriteBatch.End();
    }
    // [/snippet:SplitScreen]
}
